' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
'  
' By agreeing to this license you and any business entity you represent are 
' legally bound to the AllBinary Open License Version 1 legal agreement. 
'  
' You may obtain the AllBinary Open License Version 1 legal agreement from 
' AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
'  
' Created By: Travis Berthelot 
'   
Namespace AllBinary

    Public Class J2SEUtil
        Public Shared f_instance As J2SEUtil

        Shared Sub New()
            J2SEUtil.f_instance = New J2SEUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As J2SEUtil
        Return J2SEUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getHashMapAsArray(ByVal hashMap As HashMap) As Object()
        Dim objectArray As Object() = hashMap.keySet().toArray()
        Return objectArray
        End Function
    

        Public Overridable Overloads Function getMapAsArray(ByVal map_ As Map) As Object()
        Dim objectArray As Object() = map_.keySet().toArray()
        Return objectArray
        End Function
    

        Public Overridable Overloads Function getSetAsArray(ByVal [set] As [Set]) As Object()
        Dim objectArray As Object() = [set].toArray()
        Return objectArray
        End Function
    End Class

End Namespace

