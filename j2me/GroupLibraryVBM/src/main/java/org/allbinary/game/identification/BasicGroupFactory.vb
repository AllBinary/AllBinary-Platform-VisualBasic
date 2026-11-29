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

    Public Class BasicGroupFactory
        Public f_NAME As String
        Public f_NO_SUCH_GROUP As String
        Public f_GOOD As Group
        Public f_ENEMY As Group
        Public f_ENEMY_ON_LEVEL As Group
        Public f_NONE As Group
        Public f_GOOD_ARRAY As Group()
        Public f_ENEMY_ARRAY As Group()
        Public f_ENEMY_ON_LEVEL_ARRAY As Group()
        Public f_NONE_ARRAY As Group()
        Public Shared f_instance As Object

        Shared Sub New()
            BasicGroupFactory.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Public Sub New()
            Me.jfields_BasicGroupFactory()
        End Sub

        Private Sub jfields_BasicGroupFactory()
            Me.f_NAME = "GROUP_NAME"
            Me.f_NO_SUCH_GROUP = "No Such Group: "
            Me.f_GOOD = New Group("Good Guys", CShort(0))
            Me.f_ENEMY = New Group("Bad Guys", CShort(1))
            Me.f_ENEMY_ON_LEVEL = New Group("Bad Guys on Level", CShort(2))
            Me.f_NONE = New Group("Not On A Team", CShort(3))
            Me.f_GOOD_ARRAY = New Group() {Me.f_GOOD}
            Me.f_ENEMY_ARRAY = New Group() {Me.f_ENEMY}
            Me.f_ENEMY_ON_LEVEL_ARRAY = New Group() {Me.f_ENEMY, Me.f_ENEMY_ON_LEVEL}
            Me.f_NONE_ARRAY = New Group() {Me.f_NONE}
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicGroupFactory
        If JR.same(BasicGroupFactory.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            BasicGroupFactory.f_instance = New BasicGroupFactory()
        End If
        Return CType(BasicGroupFactory.f_instance, BasicGroupFactory)
        End Function
    End Class

End Namespace

