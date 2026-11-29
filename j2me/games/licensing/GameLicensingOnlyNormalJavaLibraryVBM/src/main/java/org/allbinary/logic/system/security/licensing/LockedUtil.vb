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

    Public Class LockedUtil
        Implements LockedUtilInterface
        Public Shared f_instance As LockedUtil

        Shared Sub New()
            LockedUtil.f_instance = New LockedUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As LockedUtil
        Return LockedUtil.f_instance
        End Function
    

        Public Overridable Overloads Function isLocked() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function isLockedFeature(ByVal lockableFeatrue As LockableFeature) As Boolean
        Return False
        End Function

        Private Function jimpl_LockedUtilInterface_isLocked_1() As Boolean Implements LockedUtilInterface.isLocked
            Return Me.isLocked()
        End Function

        Private Function jimpl_LockedUtilInterface_isLockedFeature_2(ByVal jp0 As LockableFeature) As Boolean Implements LockedUtilInterface.isLockedFeature
            Return Me.isLockedFeature(jp0)
        End Function
    End Class

End Namespace

