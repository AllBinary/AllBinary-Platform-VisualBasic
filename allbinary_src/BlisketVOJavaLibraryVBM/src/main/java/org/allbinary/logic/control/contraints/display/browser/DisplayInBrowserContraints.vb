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

    Public Class DisplayInBrowserContraints
        Implements DisplayInBrowserContraintsInterface
        Public f_frameable As Boolean
        Public f_mountable As Boolean
        Public f_quickFrameable As Boolean
        Public f_mountedLink As String
    

        Public Sub New(ByVal node_ As Node)
        End Sub
    

        Public Overridable Overloads Function isMountable() As Boolean
        Return Me.f_mountable
        End Function
    

        Public Overridable Overloads Sub setMountable(ByVal mountable As Boolean)
        Me.f_mountable = mountable
        End Sub
    

        Public Overridable Overloads Function isFrameable() As Boolean
        Return Me.f_frameable
        End Function
    

        Public Overridable Overloads Sub setFrameable(ByVal frameable As Boolean)
        Me.f_frameable = frameable
        End Sub
    

        Public Overridable Overloads Function isQuickFrameable() As Boolean
        Return Me.f_quickFrameable
        End Function
    

        Public Overridable Overloads Sub setQuickFrameable(ByVal quickFrameable As Boolean)
        Me.f_quickFrameable = quickFrameable
        End Sub
    

        Public Overridable Overloads Function getMountedLink() As String
        Return Me.f_mountedLink
        End Function
    

        Public Overridable Overloads Sub setMountedLink(ByVal mountedLink As String)
        Me.f_mountedLink = mountedLink
        End Sub

        Private Function jimpl_DisplayInBrowserContraintsInterface_isMountable_1() As Boolean Implements DisplayInBrowserContraintsInterface.isMountable
            Return Me.isMountable()
        End Function

        Private Function jimpl_DisplayInBrowserContraintsInterface_isFrameable_2() As Boolean Implements DisplayInBrowserContraintsInterface.isFrameable
            Return Me.isFrameable()
        End Function

        Private Function jimpl_DisplayInBrowserContraintsInterface_isQuickFrameable_3() As Boolean Implements DisplayInBrowserContraintsInterface.isQuickFrameable
            Return Me.isQuickFrameable()
        End Function

        Private Sub jimpl_DisplayInBrowserContraintsInterface_setMountable_4(ByVal jp0 As Boolean) Implements DisplayInBrowserContraintsInterface.setMountable
            Me.setMountable(jp0)
        End Sub

        Private Sub jimpl_DisplayInBrowserContraintsInterface_setFrameable_5(ByVal jp0 As Boolean) Implements DisplayInBrowserContraintsInterface.setFrameable
            Me.setFrameable(jp0)
        End Sub

        Private Sub jimpl_DisplayInBrowserContraintsInterface_setQuickFrameable_6(ByVal jp0 As Boolean) Implements DisplayInBrowserContraintsInterface.setQuickFrameable
            Me.setQuickFrameable(jp0)
        End Sub

        Private Sub jimpl_DisplayInBrowserContraintsInterface_setMountedLink_7(ByVal jp0 As String) Implements DisplayInBrowserContraintsInterface.setMountedLink
            Me.setMountedLink(jp0)
        End Sub

        Private Function jimpl_DisplayInBrowserContraintsInterface_getMountedLink_8() As String Implements DisplayInBrowserContraintsInterface.getMountedLink
            Return Me.getMountedLink()
        End Function
    End Class

End Namespace

