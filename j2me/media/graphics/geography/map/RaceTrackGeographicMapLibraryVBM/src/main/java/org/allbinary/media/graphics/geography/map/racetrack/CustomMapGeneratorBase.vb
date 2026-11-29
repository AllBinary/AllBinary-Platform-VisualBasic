' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class CustomMapGeneratorBase

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub copyMapIntoCustomMap()
        End Sub
    

        Public Overridable Overloads Function getCustomMapArray() As Integer()()
        Return NullUtil.getInstance().f_NULL_INT_ARRAY_ARRAY
        End Function
    

        Public Overridable Overloads Function getCustomType(ByVal column As Integer, ByVal row As Integer, ByVal currentType As Integer) As Integer
        Return -1
        End Function
    End Class

End Namespace

