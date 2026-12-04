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

    Public Class MineWeaponResources
        Inherits BasicGameResources
        Public f_DROP_TEXT_RESOURCE As String
        Public f_DROP_RESOURCE As String
        Public f_DROP_ICON_RESOURCE As String
        Public Shared f_instance As Object

        Shared Sub New()
            MineWeaponResources.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_MineWeaponResources()
            Me.f_DROP_TEXT_RESOURCE = "/mine_drop_text_20_by_20.png"
            Me.f_DROP_RESOURCE = "/mine_drop_20_by_20.png"
            Me.f_DROP_ICON_RESOURCE = "/mine_drop_icon_20_by_20.png"
        End Sub
    

        Public Shared Overloads Function getInstance() As MineWeaponResources
        If JR.same(MineWeaponResources.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            MineWeaponResources.f_instance = New MineWeaponResources()
        End If
        Return CType(MineWeaponResources.f_instance, MineWeaponResources)
        End Function
    

        Public Sub New()
            Me.jfields_MineWeaponResources()
        Dim ROOT As String = "/mine"
        Dim SMALL As String = "_20_by_20.png"
        Dim MEDIUM As String = SMALL
        Dim SIZE_FOUR As String = SMALL
        Dim SIZE_FIVE As String = SMALL
        Dim SIZE_SIX As String = SMALL
        Dim SIZE_ As String() = New String() {SMALL, MEDIUM, SIZE_FOUR, SIZE_FIVE, SIZE_SIX}
        MyBase.init(ROOT, SIZE_)
        End Sub
    End Class

End Namespace

