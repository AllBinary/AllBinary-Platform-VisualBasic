' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class GameAdStateFactory
        Implements GameAdStateFactoryInterface
        Public f_gameAdStateArray As GameAdState()
        Public f_gameAdState As GameAdState
        Public Shared f_instance As GameAdStateFactory

        Shared Sub New()
            GameAdStateFactory.f_instance = New GameAdStateFactory()
        End Sub

        Public Sub New()
            Me.jfields_GameAdStateFactory()
        End Sub

        Private Sub jfields_GameAdStateFactory()
            Me.f_gameAdStateArray = New GameAdState() {New GameAdState(New AppNameLicensingAdConfiguration())}
            Me.f_gameAdState = Me.f_gameAdStateArray(0)
        End Sub
    

        Public Shared Overloads Function getInstance() As GameAdStateFactory
        Return GameAdStateFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getCurrentInstance() As GameAdState
        Return Me.f_gameAdState
        End Function
    

        Public Overridable Overloads Function getInstanceForApp(ByVal softwareInformation_ As SoftwareInformation) As GameAdStateBase
        Me.f_gameAdState = Me.f_gameAdStateArray(0)
        Return Me.f_gameAdStateArray(0)
        End Function
    

        Public Overridable Overloads Function isEnabled() As Boolean
        Return False
        End Function

        Private Function jimpl_GameAdStateFactoryInterface_getInstanceForApp_1(ByVal jp0 As SoftwareInformation) As GameAdStateBase Implements GameAdStateFactoryInterface.getInstanceForApp
            Return Me.getInstanceForApp(jp0)
        End Function
    End Class

End Namespace

