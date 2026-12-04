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

    Public Class InputMappingHelpPaintable
        Inherits HelpPaintable
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_commonSeps As CommonSeps
        Public f_stringUtil As StringUtil
        Public f_basicColorFactory As BasicColorFactory
        Public f_NONE As GameKey
        Public f_EMPTY_STRING As String
        Public f_gameInputMappingArray As GameInputMapping()
        Public f_keyMappingArray As BasicArrayList()
        Public f_actionBasicColor As BasicColor()
        Public f_inputBasicColorArray As BasicColor()()
        Public f_selectedBasicColor As BasicColor
        Public f_updateMyFontProperties As UpdateMyFontProperties
        Public Const f_AND As String = " and "
        Public Const f_SEP As String = ", "
        Public Const f_MORE_THAN_TWO_IN_LIST_AND As String = ", and "

        Private Sub jfields_InputMappingHelpPaintable()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_commonSeps = CommonSeps.getInstance()
            Me.f_stringUtil = StringUtil.getInstance()
            Me.f_basicColorFactory = BasicColorFactory.getInstance()
            Me.f_NONE = GameKeyFactory.getInstance().f_NONE
            Me.f_EMPTY_STRING = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_keyMappingArray = New BasicArrayList((0) - 1) {}
            Me.f_actionBasicColor = BasicColorUtil.getInstance().f_ZERO_ARRAY
            Me.f_inputBasicColorArray = JR.newArray2(Of BasicColor)(0, 0)
            Me.f_updateMyFontProperties = New UpdateMyFontProperties()
        End Sub
    

        Public Sub New(ByVal gameInputMappingArray As GameInputMapping(), ByVal backgroundBasicColor As BasicColor, ByVal basicColor_ As BasicColor)
            MyBase.New("Input Mapping", backgroundBasicColor, basicColor_)
            Me.jfields_InputMappingHelpPaintable()
        
        Me.f_gameInputMappingArray = gameInputMappingArray
        Me.update(Me.f_NONE, Me.f_NONE)
        If (JR.same(backgroundBasicColor, Me.f_basicColorFactory.f_WHITE)) OrElse (JR.same(basicColor_, Me.f_basicColorFactory.f_WHITE)) Then
            Me.f_selectedBasicColor = Me.f_basicColorFactory.f_RED
        Else
            Me.f_selectedBasicColor = Me.f_basicColorFactory.f_WHITE
        End If
        End Sub
    

        Public Overloads Overrides Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Dim updateMyFontProperties_ As UpdateMyFontProperties = New UpdateMyFontProperties()
        updateMyFontProperties_.f_charHeight = font_.getHeight()
        Dim stringMaker_ As StringMaker = New StringMaker()
        Dim inputInfo As String() = Me.f_inputInfo
        Dim size As Integer = inputInfo.Length
        updateMyFontProperties_.f_actionStringArray = New String((size) - 1) {}
        updateMyFontProperties_.f_keymappingBeginWidthArray = New Integer((size) - 1) {}
        updateMyFontProperties_.f_actionStringDeltaXArray = New Integer((size) - 1) {}
        updateMyFontProperties_.f_inputDeltaXArray = JR.newArray2(Of Integer)(size, 0)
        updateMyFontProperties_.f_sepArray = JR.newArray2(Of String)(size, 0)
        updateMyFontProperties_.f_sepWidthArray = JR.newArray2(Of Integer)(size, 0)
        Dim list As BasicArrayList = Nothing
        Dim keyMappings As String = Nothing
        Dim actionString As String = Nothing
        Dim input_ As Input = Nothing
        Dim size2 As Integer = 0
        If True Then
        Dim index As Integer = 0
        Do While index < size
            list = Me.f_keyMappingArray(index)
            keyMappings = Me.[get](list)
            stringMaker_.delete(0, stringMaker_.length())
            actionString = JR.toString(stringMaker_.append(inputInfo(index)).append(Me.f_commonSeps.f_COLON).append(Me.f_commonSeps.f_SPACE).append(Me.f_commonSeps.f_SPACE))
            updateMyFontProperties_.f_actionStringArray(index) = actionString
            stringMaker_.delete(0, stringMaker_.length())
            updateMyFontProperties_.f_keymappingBeginWidthArray(index) = (font_.stringWidth(JR.toString(stringMaker_.append(updateMyFontProperties_.f_actionStringArray(index)).append(keyMappings))) >> 1)
            updateMyFontProperties_.f_actionStringDeltaXArray(index) = font_.stringWidth(actionString)
            size2 = list.size()
            updateMyFontProperties_.f_inputDeltaXArray(index) = New Integer((size2) - 1) {}
            updateMyFontProperties_.f_sepArray(index) = New String((size2) - 1) {}
            updateMyFontProperties_.f_sepWidthArray(index) = New Integer((size2) - 1) {}
            If True Then
            Dim index2 As Integer = 0
            Do While index2 < size2
                input_ = CType(list.f_objectArray(index2), Input)
                updateMyFontProperties_.f_inputDeltaXArray(index)(index2) = font_.stringWidth(input_.getName())
                updateMyFontProperties_.f_sepArray(index)(index2) = Me.f_EMPTY_STRING
                If (index2 + 1) < list.size() Then
                    If list.size() = 2 Then
                        updateMyFontProperties_.f_sepArray(index)(index2) = InputMappingHelpPaintable.f_AND
                    Else
                        If (index2 + 2) = list.size() Then
                            updateMyFontProperties_.f_sepArray(index)(index2) = InputMappingHelpPaintable.f_MORE_THAN_TWO_IN_LIST_AND
                        Else
                            updateMyFontProperties_.f_sepArray(index)(index2) = InputMappingHelpPaintable.f_SEP
                        End If
                    End If
                End If
                If Not JR.same(updateMyFontProperties_.f_sepArray(index)(index2), Me.f_EMPTY_STRING) Then
                    updateMyFontProperties_.f_sepWidthArray(index)(index2) = font_.stringWidth(updateMyFontProperties_.f_sepArray(index)(index2))
                End If
            jcontinue2:
                index2 += 1
            Loop
            End If
            jbreak2:
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.f_updateMyFontProperties = updateMyFontProperties_
        MyBase.updateMeasurement(graphics_)
        End Sub
    

        Public Overridable Overloads Sub update(ByVal selectedGameKey As GameKey, ByVal selectedInput As Input)
        Dim stringMaker_ As StringMaker = New StringMaker()
        Me.f_logUtil.putF(JR.toString(stringMaker_.append(CommonLabels.getInstance().f_START_LABEL).append("selected GameKey: ").append(Me.f_stringUtil.toString(selectedGameKey)).append(" Input: ").append(Me.f_stringUtil.toString(selectedInput))), Me, Me.f_commonStrings.f_UPDATE)
        Dim gameKeyMapping As PersistentInputMapping = PlatformInputMappingFactory.getInstance().getPersistentInputMappingInstance()
        Dim size As Integer = Me.f_gameInputMappingArray.Length
        Dim keyInfo As String() = New String((size) - 1) {}
        Dim keyMappingArray As BasicArrayList() = New BasicArrayList((size) - 1) {}
        Dim actionBasicColor As BasicColor() = New BasicColor((size) - 1) {}
        Dim inputBasicColorArray As BasicColor()() = New BasicColor((size) - 1)() {}
        Dim gameInputMapping_ As GameInputMapping = Nothing
        Dim gameKey_ As GameKey = Nothing
        Dim list As BasicArrayList = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            gameInputMapping_ = Me.f_gameInputMappingArray(index)
            gameKey_ = gameInputMapping_.getGameKey()
            list = gameKeyMapping.getInputMapping().getMappedInput(gameKey_)
            Dim size2 As Integer = list.size()
            inputBasicColorArray(index) = New BasicColor((size2) - 1) {}
            If True Then
            Dim index2 As Integer = 0
            Do While index2 < size2
                inputBasicColorArray(index)(index2) = Me.f_basicColor
            jcontinue4:
                index2 += 1
            Loop
            End If
            jbreak4:
            If JR.same(gameKey_, selectedGameKey) Then
                stringMaker_.delete(0, stringMaker_.length())
                Me.f_logUtil.putF(JR.toString(stringMaker_.append("Found: selected GameKey: ").append(Me.f_stringUtil.toString(selectedGameKey))), Me, Me.f_commonStrings.f_UPDATE)
                actionBasicColor(index) = Me.f_selectedBasicColor
                Dim indexOfSelectedInput As Integer = list.indexOf(selectedInput)
                If indexOfSelectedInput >= 0 Then
                    stringMaker_.delete(0, stringMaker_.length())
                    Me.f_logUtil.putF(JR.toString(stringMaker_.append("Found: selected Input: ").append(Me.f_stringUtil.toString(selectedInput))), Me, Me.f_commonStrings.f_UPDATE)
                    inputBasicColorArray(index)(indexOfSelectedInput) = Me.f_selectedBasicColor
                End If
            Else
                actionBasicColor(index) = Me.f_basicColor
            End If
            keyInfo(index) = gameInputMapping_.getName()
            keyMappingArray(index) = list
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Me.f_keyMappingArray = keyMappingArray
        Me.f_actionBasicColor = actionBasicColor
        Me.f_inputBasicColorArray = inputBasicColorArray
        MyBase.setInputInfoP(keyInfo)
        Me.f_myFontProcessor = Me.f_updateMyFontProcessor
        End Sub
    

        Public Overloads Function [get](ByVal keyList As BasicArrayList) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim key As Input = Nothing
        Dim size As Integer = keyList.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            key = CType(keyList.f_objectArray(index), Input)
            stringBuffer.append(key.getName())
            If (index + 1) < keyList.size() Then
                If keyList.size() = 2 Then
                    stringBuffer.append(InputMappingHelpPaintable.f_AND)
                Else
                    If (index + 2) = keyList.size() Then
                        stringBuffer.append(InputMappingHelpPaintable.f_MORE_THAN_TWO_IN_LIST_AND)
                    Else
                        stringBuffer.append(InputMappingHelpPaintable.f_SEP)
                    End If
                End If
            End If
        jcontinue5:
            index += 1
        Loop
        End If
        jbreak5:
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_myFontProcessor.process(graphics_)
        Dim halfWidth As Integer = Me.f_displayInfo.getLastHalfWidth()
        graphics_.setColor(Me.f_basicColor.intValue())
        graphics_.drawString(Me.f_title, halfWidth - Me.f_titleBeginWidth, Me.f_updateMyFontProperties.f_charHeight, Me.f_anchor)
        Dim inputInfo As String() = Me.f_inputInfo
        Dim size As Integer = inputInfo.Length
        Dim y As Integer = 0
        Dim deltaX As Integer = 0
        Dim size2 As Integer = 0
        Dim actionString As String = Nothing
        Dim input_ As Input = Nothing
        Dim list As BasicArrayList = Nothing
        Dim sep As String = Nothing
        Dim beginWidth As Integer = 0
        If True Then
        Dim index As Integer = 0
        Do While index < size
            y = (index + 3) * Me.f_updateMyFontProperties.f_charHeight
            deltaX = 0
            list = Me.f_keyMappingArray(index)
            size2 = list.size()
            beginWidth = Me.f_updateMyFontProperties.f_keymappingBeginWidthArray(index)
            graphics_.setColor(Me.f_actionBasicColor(index).intValue())
            actionString = Me.f_updateMyFontProperties.f_actionStringArray(index)
            graphics_.drawString(actionString, (halfWidth - beginWidth) + deltaX, y, Me.f_anchor)
            deltaX = deltaX + Me.f_updateMyFontProperties.f_actionStringDeltaXArray(index)
            If True Then
            Dim index2 As Integer = 0
            Do While index2 < size2
                input_ = CType(list.f_objectArray(index2), Input)
                graphics_.setColor(Me.f_inputBasicColorArray(index)(index2).intValue())
                graphics_.drawString(input_.getName(), (halfWidth - beginWidth) + deltaX, y, Me.f_anchor)
                deltaX = deltaX + Me.f_updateMyFontProperties.f_inputDeltaXArray(index)(index2)
                sep = Me.f_updateMyFontProperties.f_sepArray(index)(index2)
                graphics_.setColor(Me.f_basicColor.intValue())
                graphics_.drawString(sep, (halfWidth - beginWidth) + deltaX, y, Me.f_anchor)
                deltaX = deltaX + Me.f_updateMyFontProperties.f_sepWidthArray(index)(index2)
            jcontinue7:
                index2 += 1
            Loop
            End If
            jbreak7:
        jcontinue6:
            index += 1
        Loop
        End If
        jbreak6:
        End Sub
    End Class

End Namespace

