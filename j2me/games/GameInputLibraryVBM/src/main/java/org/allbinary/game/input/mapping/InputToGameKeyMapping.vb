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

    Public Class InputToGameKeyMapping
        Inherits InputMapping
        Public f_gameKeyFactory As GameKeyFactory
        Public f_mappedGameKeys As GameKey()
        Public f_platformToGameKeyMapping As GameKey()
        Public f_negativePlatformToGameKeyMapping As GameKey()
        Public Shared f_instance As Object

        Shared Sub New()
            InputToGameKeyMapping.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_InputToGameKeyMapping()
            Me.f_gameKeyFactory = GameKeyFactory.getInstance()
            Me.f_mappedGameKeys = New GameKey() {Me.f_gameKeyFactory.f_UP, Me.f_gameKeyFactory.f_DOWN, Me.f_gameKeyFactory.f_LEFT, Me.f_gameKeyFactory.f_RIGHT}
            Me.f_platformToGameKeyMapping = New GameKey((InputFactory.getInstance().f_MAX) - 1) {}
            Me.f_negativePlatformToGameKeyMapping = New GameKey((0) - 1) {}
        End Sub
    

        Public Shared Overloads Function getNullInstance() As InputToGameKeyMapping
        If JR.same(InputToGameKeyMapping.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            InputToGameKeyMapping.f_instance = New InputToGameKeyMapping()
        End If
        Return CType(InputToGameKeyMapping.f_instance, InputToGameKeyMapping)
        End Function
    

        Public Sub New()
            Me.jfields_InputToGameKeyMapping()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.clear()
        End Sub
    

        Public Overloads Sub clear()
        If True Then
        Dim index As Integer = Me.f_platformToGameKeyMapping.Length - 1
        Do While index >= 0
            Me.f_platformToGameKeyMapping(index) = Me.f_gameKeyFactory.f_NONE
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Sub removeAll()
        MyBase.removeAll()
        Me.clear()
        End Sub
    

        Public Overloads Overrides Sub addMapping(ByVal inputToGameKeyMapping As InputToGameKeyMapping)
        If True Then
        Dim index As Integer = inputToGameKeyMapping.getMaxMappable() - 1
        Do While index >= 0
            Dim input As Input = inputToGameKeyMapping.getInstance(index)
            If Not JR.same(input, Me.f_gameKeyFactory.f_NONE) Then
                Me.addAll(input, inputToGameKeyMapping.getMappedInput(input))
            End If
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overloads Sub addAll(ByVal input As Input, ByVal list As BasicArrayList)
        If True Then
        Dim index As Integer = list.size() - 1
        Do While index >= 0
            Dim mappedToInput As Input = CType(list.f_objectArray(index), Input)
            Me.add(input, mappedToInput)
        jcontinue3:
            index -= 1
        Loop
        End If
        jbreak3:
        End Sub
    

        Public Overloads Overrides Sub add(ByVal input As Input, ByVal mappedToInput As Input)
        MyBase.add(input, mappedToInput)
        Me.[set](input, mappedToInput)
        End Sub
    

        Public Overloads Overrides Sub remove(ByVal input As Input, ByVal mappedToInput As Input)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(CommonLabels.getInstance().f_START_LABEL).append(StringUtil.getInstance().toString(input)).append(" == ").append(StringUtil.getInstance().toString(mappedToInput))), Me, "InputToGameKeyMapping::remove")
        MyBase.remove(input, mappedToInput)
        Me.[set](input, Me.f_gameKeyFactory.f_NONE)
        End Sub
    

        Public Overloads Sub [set](ByVal input As Input, ByVal mappedToInput As Input)
        Dim id As Integer = mappedToInput.getId()
        If (id >= 0) AndAlso (id < Me.f_platformToGameKeyMapping.Length) Then
            Me.f_platformToGameKeyMapping(id) = CType(input, GameKey)
        End If
        End Sub
    

        Public Overridable Overloads Function getMaxMappable() As Integer
        Return Me.f_platformToGameKeyMapping.Length
        End Function
    

        Public Overridable Overloads Function getReverseInstance(ByVal id As Integer) As BasicArrayList
        Dim list As BasicArrayList = New BasicArrayListD()
        Dim inputFactory As InputFactory = InputFactory.getInstance()
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_platformToGameKeyMapping.Length
            If Me.f_platformToGameKeyMapping(index).getId() = id Then
                Dim input As Input = inputFactory.getInstanceById(index)
                If input IsNot Nothing Then
                    list.add(input)
                End If
            End If
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        Return list
        End Function
    

        Public Overloads Sub initGameKey(ByVal canvas As Canvas, ByVal gameKey As GameKey)
        Dim key As Integer = canvas.getKeyCode(gameKey.getId())
        If (key < 0) AndAlso ((-(key)) < Me.f_negativePlatformToGameKeyMapping.Length) Then
            Me.f_negativePlatformToGameKeyMapping(-(key)) = gameKey
        ElseIf key > 0 Then
            If JR.same(Me.f_platformToGameKeyMapping(key), Me.f_gameKeyFactory.f_NONE) Then
                Me.f_platformToGameKeyMapping(key) = gameKey
            End If
        Else
            PreLogUtil.putOE(JR.toString(New StringMaker().append(JR.toString(gameKey)).append(CommonSeps.getInstance().f_COLON_SEP).appendint(key)), Me, Me.f_commonStrings.f_INIT, New JException())
        End If
        End Sub
    

        Public Overloads Function getSmallestCanvasGameKeyCode(ByVal canvas As Canvas) As Integer
        Dim nextKey As Integer = 0
        Dim smallestKey As Integer = 0
        If True Then
        Dim index As Integer = Me.f_mappedGameKeys.Length
        Do While (JR.preDec(index)) >= 0
            nextKey = canvas.getKeyCode(Me.f_mappedGameKeys(index).getId())
            If nextKey < smallestKey Then
                smallestKey = nextKey
            End If
        jcontinue5:
        Loop
        End If
        jbreak5:
        Return smallestKey
        End Function
    

        Public Overridable Overloads Sub init(ByVal canvas As Canvas)
        Try
            Dim negativePlatformToGameKeyMapping As GameKey() = New GameKey((0) - 1) {}
            Dim smallestKey As Integer = Me.getSmallestCanvasGameKeyCode(canvas)
            If smallestKey < 0 Then
                smallestKey -= 1
                If smallestKey < (-256) Then
                    smallestKey = -256
                End If
                negativePlatformToGameKeyMapping = New GameKey((-(smallestKey)) - 1) {}
                If True Then
                Dim index As Integer = negativePlatformToGameKeyMapping.Length
                Do While (JR.preDec(index)) >= 0
                    negativePlatformToGameKeyMapping(index) = Me.f_gameKeyFactory.f_NONE
                jcontinue6:
                Loop
                End If
                jbreak6:
                Me.f_negativePlatformToGameKeyMapping = negativePlatformToGameKeyMapping
            End If
            If True Then
            Dim index As Integer = Me.f_mappedGameKeys.Length
            Do While (JR.preDec(index)) >= 0
                Me.initGameKey(canvas, Me.f_mappedGameKeys(index))
            jcontinue7:
            Loop
            End If
            jbreak7:
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JThrowable Then
                Dim t As JThrowable = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_INIT, t)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getInstanceForCanvas(ByVal canvas As Canvas, ByVal id As Integer) As GameKey
        If (id >= 0) AndAlso (id < Me.f_platformToGameKeyMapping.Length) Then
            Return Me.f_platformToGameKeyMapping(id)
        ElseIf (id < 0) AndAlso ((-(id)) < Me.f_negativePlatformToGameKeyMapping.Length) Then
            Return Me.f_negativePlatformToGameKeyMapping(-(id))
        Else
            Return Me.f_gameKeyFactory.f_NONE
        End If
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal id As Integer) As GameKey
        If (id >= 0) AndAlso (id < Me.f_platformToGameKeyMapping.Length) Then
            Return Me.f_platformToGameKeyMapping(id)
        ElseIf (id < 0) AndAlso ((-(id)) < Me.f_negativePlatformToGameKeyMapping.Length) Then
            Return Me.f_negativePlatformToGameKeyMapping(-(id))
        Else
            Return Me.f_gameKeyFactory.f_NONE
        End If
        End Function
    End Class

End Namespace

