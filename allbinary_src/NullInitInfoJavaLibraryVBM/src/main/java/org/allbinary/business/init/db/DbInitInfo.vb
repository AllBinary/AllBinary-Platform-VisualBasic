' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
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

    Public Class DbInitInfo
        Inherits DbConnectionInfo
    

        Public Sub New(ByVal initFileName As String, ByVal read As Boolean)
            MyBase.New()
        
        End Sub
    

        Public Overloads Overrides Function getUrl() As String
        Dim url As String = MyBase.getUrl()
        PreLogUtil.put("Url: " & JR.str(url), Me, "getUrl")
        Return url
        End Function
    

        Public Overridable Overloads Sub write()
        End Sub
    

        Public Overloads Sub load()
        End Sub
    

        Public Overridable Overloads Sub setHasRead(ByVal value As Boolean)
        End Sub
    End Class

End Namespace

