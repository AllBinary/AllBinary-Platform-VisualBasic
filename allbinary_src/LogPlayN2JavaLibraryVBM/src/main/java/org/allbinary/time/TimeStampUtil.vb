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

    Public Class TimeStampUtil
        Public Shared f_instance As TimeStampUtil

        Shared Sub New()
            TimeStampUtil.f_instance = New TimeStampUtil()
        End Sub
    

        Public Shared Overloads Function getInstance() As TimeStampUtil
        Return TimeStampUtil.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getAsString() As String
        Dim simpleDataFormat As DateTimeFormat = DateTimeFormat.getFormat("yyyy-MM-dd HH:mm:ss.SSS")
        Dim [date] As [Date] = New [Date]()
        Return simpleDataFormat.format([date])
        End Function
    End Class

End Namespace

