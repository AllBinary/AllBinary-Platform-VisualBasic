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

    Public Class LicenseLevelUtil
        Public Shared f_instance As LicenseLevelUtil

        Shared Sub New()
            LicenseLevelUtil.f_instance = New LicenseLevelUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As LicenseLevelUtil
        Return LicenseLevelUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getMaxLevel(ByVal maxLevel As Integer, ByVal demoLevel As Integer) As Integer
        Return demoLevel
        End Function
    End Class

End Namespace

