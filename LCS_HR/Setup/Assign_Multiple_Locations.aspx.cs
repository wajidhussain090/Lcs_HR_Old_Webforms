using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Setup_Assign_Multiple_Locations : System.Web.UI.Page
{
    public List<LocationModel> list = new List<LocationModel>();
    protected void Page_Load(object sender, EventArgs e)
    {
        //list.Add(new LocationModel { LocationId = 1, LocationName = "PECHS", CityName = "cityname", ZoneName = "zone name", CountryName = "pakistan" });
        //list.Add(new LocationModel { LocationId = 2, LocationName = "Korangi", CityName = "cityname", ZoneName = "zone name", CountryName = "pakistan" });
        if (!IsPostBack)
        {


            getLocationsData();



        }
    }


    protected void btnreset_Click(object sender, EventArgs e)
    {

    }

    private void getLocationsData()
    {
        using (var _connection = DAL.GetConnection())
        {

            list = _connection.QueryAsync<LocationModel>(@"SELECT
loc.LocationID AS LocationId,
CONCAT(loc.LocationName,' (',lt.ShortName,')') AS LocationName,
city.CityName,
zone.`Name` AS `ZoneName`,
coun.Name AS CountryName
FROM
`lcs_Setup`.locations loc
INNER JOIN `lcs_Setup`.citytest city
ON loc.CityID = city.CityID
AND city.IsActive = 1
INNER JOIN `lcs_Setup`.`zone` zone
ON zone.ZoneID = city.`ZoneID`
AND zone.IsActive = 1
INNER JOIN `lcs_Setup`.country coun
ON city.CountryID = coun.CountryID
AND coun.IsActive = 1
INNER JOIN `lcs_setup`.`location_type` lt ON lt.ID = loc.`LocationTypeID` AND lt.IsDeleted =0
WHERE loc.LocationTypeID NOT IN(1, 2)
ORDER BY zone.`Name`;", commandTimeout: int.MaxValue).Result.ToList();
        }
    }



    [System.Web.Services.WebMethod]
    public async static Task<string> SaveLocations(string empNo, List<int> locIds)
    {
        try { 
        if (locIds != null && !string.IsNullOrEmpty(empNo))
        {
                empNo = empNo.PadLeft(14, '0');
            var _con = DAL.GetConnection();

            string query = @"INSERT INTO `lcs_hr`.`allot_multiple_locations`(Emp_no,`LocationId`,CreatedBy,CreatedDate)  
VALUES(@EmpNo, @locId, @createby, Now()) ON DUPLICATE KEY UPDATE Emp_no=@EmpNo,`LocationId`=@locId ,IsDeleted = b'0',UpdateBy= @createby,Updateddate=Now(); ";

            await _con.ExecuteAsync(query, locIds.Select(x => new
            {
                @EmpNo = empNo,
                @locId = x,
                @createby = StateHelper.userid,

            }));

                string loc = GetLocations(empNo);
                if (!string.IsNullOrEmpty(loc))
                {
                    List<int> TagIds = loc.Split(',').Select(int.Parse).ToList();

                    List<int> deletionIds = TagIds.Where(p => locIds.All(p2 => p2 != p)).ToList();
                    if (deletionIds.Count > 0)
                    {
                        string deleteQuery = string.Empty;
                        deleteQuery = @"Update `lcs_hr`.`allot_multiple_locations` Set IsDeleted = b'1' Where Emp_no =  @EmpNo And LocationId = @locId";
                        await _con.ExecuteAsync(deleteQuery, deletionIds.Select(y => new
                        {
                            @EmpNo = empNo,
                            @locId = y,


                        }));
                    }
                }
                
              
                return "Save Successfully!";
            }
            else
            {
                return "Please Select Locations or Employee";
            }
       
        }
        catch (Exception ex)
        {
            return  ex.Message;
        }
    }



    [System.Web.Services.WebMethod]
    public  static string GetLocations(string empNo)
    {
        string locIds = string.Empty;
        using (var _connection = DAL.GetConnection())
        {

            locIds =  _connection.QueryFirstOrDefault<string>(@"SELECT GROUP_CONCAT( `LocationId`) AS LocationIds FROM `allot_multiple_locations` WHERE Emp_no ="+ empNo + " AND `IsDeleted` =0;", commandTimeout: int.MaxValue);
          
        }
        return locIds;

    }
}

public class LocationModel
{

    public int LocationId { get; set; }
    public string LocationName { get; set; }
    public string CityName { get; set; }
    public string ZoneName { get; set; }
    public string CountryName { get; set; }
}