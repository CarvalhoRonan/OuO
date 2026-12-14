using System;
using System.Collections.Generic;
using System.Management;

namespace Aurora {
public static class DashboardDriveMedia {
    public static Dictionary<string,string> Read(){
        var mediaByDevice=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        try{foreach(ManagementObject disk in Machine.Query("root\\Microsoft\\Windows\\Storage","SELECT DeviceId,MediaType FROM MSFT_PhysicalDisk"))using(disk){string id=Machine.Value(disk,"DeviceId"),kind=Machine.Value(disk,"MediaType");if(kind=="3")mediaByDevice[id]="HD";else if(kind=="4")mediaByDevice[id]="SSD";}}
        catch{}
        var result=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        try{foreach(ManagementObject disk in Machine.Query("root\\cimv2","SELECT Index,MediaType,Model FROM Win32_DiskDrive"))using(disk){string index=Machine.Value(disk,"Index"),media;mediaByDevice.TryGetValue(index,out media);if(media==null){string description=Machine.Value(disk,"MediaType");string model=Machine.Value(disk,"Model");if(description.IndexOf("solid state",StringComparison.OrdinalIgnoreCase)>=0||model.IndexOf(" SSD",StringComparison.OrdinalIgnoreCase)>=0)media="SSD";else if(description.IndexOf("hard disk",StringComparison.OrdinalIgnoreCase)>=0&&model.IndexOf("SSD",StringComparison.OrdinalIgnoreCase)<0)media=null;}
            foreach(ManagementObject partition in disk.GetRelated("Win32_DiskPartition"))using(partition)foreach(ManagementObject volume in partition.GetRelated("Win32_LogicalDisk"))using(volume){string letter=Machine.Value(volume,"DeviceID");if(media!=null&&letter.Length>0)result[letter]=media;}
        }}catch{}
        return result;
    }
}
}

