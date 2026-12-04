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

    Public Class BasicInputMappingHelpPaintable
        Inherits HelpPaintable
        Public f_gameInputMappingArray As GameInputMapping()
        Public f_NONE As GameKey

        Private Sub jfields_BasicInputMappingHelpPaintable()
            Me.f_NONE = GameKeyFactory.getInstance().f_NONE
        End Sub
    

        Public Sub New(ByVal gameInputMappingArray As GameInputMapping(), ByVal basicColor_ As BasicColor)
            MyBase.New("Help Screen", BasicColorFactory.getInstance().f_BLACK, basicColor_)
            Me.jfields_BasicInputMappingHelpPaintable()
        
        Me.f_gameInputMappingArray = gameInputMappingArray
        Me.update(Me.f_NONE, Me.f_NONE)
        End Sub
    

        Public Overridable Overloads Sub update(ByVal selectedGameKey As GameKey, ByVal selectedInput As Input)
        Dim gameKeyMapping As PersistentInputMapping = PlatformInputMappingFactory.getInstance().getPersistentInputMappingInstance()
        Dim EQUAL As String = " = "
        Dim stringMaker_ As StringMaker = New StringMaker()
        Dim size As Integer = Me.f_gameInputMappingArray.Length
        Dim keyInfo As String() = New String((size) - 1) {}
        Dim gameInputMapping_ As GameInputMapping = Nothing
        Dim gameKey_ As GameKey = Nothing
        Dim list As BasicArrayList = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            gameInputMapping_ = Me.f_gameInputMappingArray(index)
            gameKey_ = gameInputMapping_.getGameKey()
            list = gameKeyMapping.getInputMapping().getMappedInput(gameKey_)
            stringMaker_.delete(0, stringMaker_.length())
            keyInfo(index) = JR.toString(stringMaker_.append(gameInputMapping_.getName()).append(EQUAL).append(Me.[get](list)))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        MyBase.setInputInfoP(keyInfo)
        End Sub
    

        Public Overloads Function [get](ByVal keyList As BasicArrayList) As String
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim [AND] As String = "and "
        Dim key As Input = Nothing
        Dim size As Integer = keyList.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            key = CType(keyList.f_objectArray(index), Input)
            stringBuffer.append(key.getName())
            If (index + 1) < keyList.size() Then
                If keyList.size() = 2 Then
                    stringBuffer.append(commonSeps_.f_SPACE).append([AND])
                Else
                    If (index + 2) = keyList.size() Then
                        stringBuffer.append(commonSeps_.f_COMMA_SEP)
                        stringBuffer.append([AND])
                    Else
                        stringBuffer.append(commonSeps_.f_COMMA_SEP)
                    End If
                End If
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

