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

    Public Class GameSkillType
        Public f_SPELL_GAME_SKILL_TYPE As String
        Public f_name As String
        Public Shared f_MANA As GameSkillType
        Public Shared f_REPLENISH As GameSkillType
        Public Shared f_TIMED As GameSkillType
        Public Shared f_ATTACK As GameSkillType
        Public Shared f_TRANSPORT As GameSkillType

        Shared Sub New()
            GameSkillType.f_MANA = New GameSkillType("Mana")
            GameSkillType.f_REPLENISH = New GameSkillType("Replenish")
            GameSkillType.f_TIMED = New GameSkillType("Timed")
            GameSkillType.f_ATTACK = New GameSkillType("Attack")
            GameSkillType.f_TRANSPORT = New GameSkillType("Transport")
        End Sub

        Private Sub jfields_GameSkillType()
            Me.f_SPELL_GAME_SKILL_TYPE = "SpellGameSkillType: "
        End Sub
    

        Public Sub New(ByVal name As String)
            Me.jfields_GameSkillType()
        Me.setName(name)
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Sub setName(ByVal name As String)
        Me.f_name = name
        End Sub
    

        Public Overrides Function ToString() As String
        Return JR.str(Me.f_SPELL_GAME_SKILL_TYPE) & JR.str(Me.getName())
        End Function
    End Class

End Namespace

