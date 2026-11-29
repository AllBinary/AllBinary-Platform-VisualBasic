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

    Public Class GameKeyEvent
        Inherits AllBinaryEventObject
        Public f_sourceId As Integer
        Public f_repeated As Boolean
        Public f_key As Integer
        Public f_gameActionKey As Integer
        Public f_originalKey As Integer
        Public Shared f_NONE As GameKeyEvent

        Shared Sub New()
            GameKeyEvent.f_NONE = New GameKeyEvent(NullUtil.getInstance().f_NULL_OBJECT, -1, -1, -1, -1, False)
        End Sub
    

        Public Shared Overloads Function createEvent(ByVal anyType As Object, ByVal sourceId As Integer, ByVal key As Integer) As GameKeyEvent
        Return New GameKeyEvent(anyType, sourceId, 0, 0, key, False)
        End Function
    

        Public Sub New(ByVal anyType As Object, ByVal sourceId As Integer, ByVal originalKey As Integer, ByVal gameActionKey As Integer, ByVal key As Integer, ByVal repeated As Boolean)
            MyBase.New(anyType)
        
        Me.f_sourceId = sourceId
        Me.setOriginalKey(originalKey)
        Me.f_key = key
        Me.setGameActionKey(gameActionKey)
        Me.setRepeatEvents(repeated)
        End Sub
    

        Public Overridable Overloads Sub init(ByVal anyType As Object)
        Me.setSource(anyType)
        End Sub
    

        Public Overloads Sub setRepeatEvents(ByVal repeated As Boolean)
        Me.f_repeated = repeated
        End Sub
    

        Public Overridable Overloads Function hasRepeatEvents() As Boolean
        Return Me.f_repeated
        End Function
    

        Public Overridable Overloads Function getKey() As Integer
        Return Me.f_key
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(("" & ChrW(10) & "Key: "))
        stringBuffer.appendint(Me.getKey())
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function getOriginalKey() As Integer
        Return Me.f_originalKey
        End Function
    

        Public Overridable Overloads Sub setOriginalKey(ByVal originalKey As Integer)
        Me.f_originalKey = originalKey
        End Sub
    

        Public Overridable Overloads Function getGameActionKey() As Integer
        Return Me.f_gameActionKey
        End Function
    

        Public Overridable Overloads Sub setGameActionKey(ByVal gameActionKey As Integer)
        Me.f_gameActionKey = gameActionKey
        End Sub
    

        Public Overridable Overloads Function getSourceId() As Integer
        Return Me.f_sourceId
        End Function
    End Class

End Namespace

