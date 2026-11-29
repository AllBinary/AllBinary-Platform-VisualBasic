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

    Public Class GeographicMapCellHistoryProgressBase
        Public Shared f_instance As GeographicMapCellHistoryProgressBase

        Shared Sub New()
            GeographicMapCellHistoryProgressBase.f_instance = New GeographicMapCellHistoryProgressBase()
        End Sub
    

        Public Shared Overloads Function getInstance() As GeographicMapCellHistoryProgressBase
        Return GeographicMapCellHistoryProgressBase.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub init()
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function isAnyProgress() As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    End Class

End Namespace

