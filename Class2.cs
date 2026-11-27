namespace TimeKeepingSystem
{
    //datalayer
    public class Class2
    {

        public string SavedTimeIn { get; private set; } = "";
        public string SavedTimeOut { get; private set; } = "";
        

        public void SaveTimes(string timeIn, string timeOut)
        {
            SavedTimeIn = timeIn;
            SavedTimeOut = timeOut;
        }
    }
}
