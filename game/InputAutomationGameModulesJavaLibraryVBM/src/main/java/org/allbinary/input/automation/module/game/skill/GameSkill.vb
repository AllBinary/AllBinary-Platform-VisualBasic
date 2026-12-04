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

    Public Class GameSkill
        Public f_gameSkillType As GameSkillType
        Public f_extra As String
        Public f_time As Integer
        Public f_vector As BasicArrayList
        Public f_GAME_SKILL_LABEL As String
        Public f_EXTRA_LABEL As String
        Public f_TIME_LABEL As String
        Public Shared f_hashMap As HashMap

        Shared Sub New()
            GameSkill.f_hashMap = StdUtil.getInstance().createHashMap()
        End Sub

        Private Sub jfields_GameSkill()
            Me.f_GAME_SKILL_LABEL = "GameSkill: "
            Me.f_EXTRA_LABEL = "Extra: "
            Me.f_TIME_LABEL = "Time: "
        End Sub
    

        Public Sub New(ByVal gameSkillType_ As GameSkillType, ByVal extra As String, ByVal time As Integer)
            Me.jfields_GameSkill()
        Me.setGameSkillType(gameSkillType_)
        Me.setExtra(extra)
        Me.setTime(time)
        Me.f_vector = New BasicArrayListD()
        GameSkill.f_hashMap.put(JR.toString(New StringMaker().append(Me.getGameSkillType().getName()).append(CommonSeps.getInstance().f_SPACE).append(extra)), Me)
        End Sub
    

        Public Overridable Overloads Function getGameSkillType() As GameSkillType
        Return Me.f_gameSkillType
        End Function
    

        Public Overridable Overloads Sub setGameSkillType(ByVal gameSkillType_ As GameSkillType)
        Me.f_gameSkillType = gameSkillType_
        End Sub
    

        Public Overridable Overloads Function getExtra() As String
        Return Me.f_extra
        End Function
    

        Public Overridable Overloads Sub setExtra(ByVal extra As String)
        Me.f_extra = extra
        End Sub
    

        Public Overridable Overloads Function getTime() As Integer
        Return Me.f_time
        End Function
    

        Public Overridable Overloads Sub setTime(ByVal time As Integer)
        Me.f_time = time
        End Sub
    

        Public Overridable Overloads Sub addProperty(ByVal gameSkillPropertyInterface_ As GameSkillPropertyInterface)
        Me.f_vector.add(gameSkillPropertyInterface_)
        End Sub
    

        Public Overridable Overloads Function getProperties() As BasicArrayList
        Return Me.f_vector
        End Function
    

        Public Shared Overloads Function getInstance(ByVal gameSkillType_ As GameSkillType, ByVal extra As String) As GameSkill
        Return CType(GameSkill.f_hashMap.[get](JR.toString(New StringMaker().append(gameSkillType_.getName()).append(CommonSeps.getInstance().f_SPACE).append(extra))), GameSkill)
        End Function
    

        Public Overrides Function ToString() As String
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_GAME_SKILL_LABEL)
        stringBuffer.append(JR.toString(Me.getGameSkillType()))
        stringBuffer.append(commonSeps_.f_SPACE)
        stringBuffer.append(Me.f_EXTRA_LABEL)
        stringBuffer.append(Me.getExtra())
        stringBuffer.append(commonSeps_.f_SPACE)
        stringBuffer.append(Me.f_TIME_LABEL)
        stringBuffer.appendlong(Me.getTime())
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

