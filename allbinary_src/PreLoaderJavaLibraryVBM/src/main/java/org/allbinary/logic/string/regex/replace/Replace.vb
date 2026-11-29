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

    Public Class Replace
        Public f_logUtil As LogUtil
        Public f_j2seUtil As J2SEUtil
        Public f_REPLACERS_ As String
        Public f_ALL As String
        Public f_FOUND_KEY As String
        Public f_hashMap As HashMap

        Private Sub jfields_Replace()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_j2seUtil = J2SEUtil.getInstance()
            Me.f_REPLACERS_ = "Replacers: "
            Me.f_ALL = "all"
            Me.f_FOUND_KEY = "found key total: "
        End Sub
    

        Public Sub New(ByVal key As String, ByVal value As String)
            Me.jfields_Replace()
        Me.f_hashMap = StdUtil.getInstance().createHashMap()
        Me.f_hashMap.put(New String() {key}, New String() {value})
        End Sub
    

        Public Sub New(ByVal keys As String(), ByVal values As String())
            Me.jfields_Replace()
        Me.f_hashMap = StdUtil.getInstance().createHashMap()
        Me.f_hashMap.put(keys, values)
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap)
            Me.jfields_Replace()
        Me.f_hashMap = hashMap
        End Sub
    

        Public Overridable Overloads Function all(ByVal replace As String) As String
        Return Me.upTo(replace, JInteger.f_MIN_VALUE)
        End Function
    

        Public Overridable Overloads Function upTo(ByVal replace As String, ByVal total As Integer) As String
        Dim newStringBuffer As StringMaker = New StringMaker()
        Dim totalNumberOfReplaces As Integer = 0
        Dim keys As String() = Nothing
        Dim values As String() = Nothing
        Dim keyArray As Object() = Me.f_j2seUtil.getHashMapAsArray(Me.f_hashMap)
        Dim size As Integer = keyArray.Length
        If True Then
        Dim index2 As Integer = 0
        Do While index2 < size
            keys = CType(keyArray(index2), String())
            values = CType(Me.f_hashMap.[get](keys), String())
            Dim foundTotal As Long = 0
            Dim index As Integer = 0
            Dim nextKey As String = Nothing
            Dim [end] As Integer = 0
            Dim nextSecondKey As String = Nothing
            Dim begin2 As Integer = 0
            Do While index < JString.length(replace)
                Dim begin As Integer = JString.indexOf(replace, keys(0), index)
                If begin <> (-1) Then
                    foundTotal += 1L
                    If (foundTotal Mod 100) = 0L Then
                        JSystem.f_out.println(JR.str(Me.f_FOUND_KEY) & JR.str(foundTotal))
                    End If
                    nextKey = keys(0)
                    [end] = begin + JString.length(nextKey)
                    newStringBuffer.delete(0, newStringBuffer.length())
                    newStringBuffer.append(JString.substring(replace, 0, begin))
                    newStringBuffer.append(values(0))
                    index = newStringBuffer.length()
                    newStringBuffer.append(JString.substring(replace, [end], JString.length(replace)))
                    replace = JR.toString(newStringBuffer)
                    If keys.Length > 1 Then
                        nextSecondKey = keys(1)
                        begin2 = JString.indexOf(replace, nextSecondKey, index)
                        If begin2 <> (-1) Then
                            Dim end2 As Integer = begin2 + JString.length(nextSecondKey)
                            newStringBuffer.delete(0, newStringBuffer.length())
                            newStringBuffer.append(JString.substring(replace, 0, begin2))
                            newStringBuffer.append(values(1))
                            index = newStringBuffer.length()
                            newStringBuffer.append(JString.substring(replace, end2, JString.length(replace)))
                            replace = JR.toString(newStringBuffer)
                        End If
                    End If
                    totalNumberOfReplaces += 1
                    If (total <> JInteger.f_MIN_VALUE) AndAlso (totalNumberOfReplaces >= total) Then
                        GoTo jbreak2
                    End If
                Else
                    GoTo jbreak2
                End If
            jcontinue2:
            Loop
            jbreak2:
        jcontinue1:
            index2 += 1
        Loop
        End If
        jbreak1:
        If totalNumberOfReplaces > 0 Then
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_REPLACE) Then
                Me.f_logUtil.putF("Total Number Of Replaces: " & JR.str(totalNumberOfReplaces), Me, Me.f_ALL)
            End If
        End If
        Return replace
        End Function
    

        Public Overridable Overloads Function line(ByVal replace As String) As String
        Dim newStringBuffer As StringMaker = New StringMaker()
        Dim totalNumberOfReplaces As Integer = 0
        Dim key As String = Nothing
        Dim value As String = Nothing
        Dim keyArray As Object() = Me.f_j2seUtil.getHashMapAsArray(Me.f_hashMap)
        Dim size As Integer = keyArray.Length
        If True Then
        Dim index2 As Integer = 0
        Do While index2 < size
            key = CType(keyArray(index2), String)
            value = CType(Me.f_hashMap.[get](key), String)
            Dim index As Integer = 0
            Do While index < JString.length(replace)
                newStringBuffer.delete(0, newStringBuffer.length())
                Dim begin As Integer = JString.indexOf(replace, key, index)
                If begin <> (-1) Then
                    JSystem.f_out.println(Me.f_FOUND_KEY)
                    Dim [end] As Integer = JString.indexOf(replace, ChrW(10), begin + JString.length(key)) + 1
                    If [end] >= 0 Then
                        newStringBuffer.append(JString.substring(replace, 0, begin))
                        index = newStringBuffer.length()
                        newStringBuffer.append(JString.substring(replace, [end], JString.length(replace)))
                        replace = JR.toString(newStringBuffer)
                        totalNumberOfReplaces += 1
                    End If
                Else
                    GoTo jbreak4
                End If
            jcontinue4:
            Loop
            jbreak4:
        jcontinue3:
            index2 += 1
        Loop
        End If
        jbreak3:
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_REPLACE) Then
            Me.f_logUtil.putF("Total Number Of Replaces: " & JR.str(totalNumberOfReplaces), Me, Me.f_ALL)
        End If
        Return replace
        End Function
    

        Public Shared Overloads Sub main(ByVal args As String())
        Try
            Dim stringUtil As StringUtil = StringUtil.getInstance()
            Dim appUrlGlobals As AppUrlGlobals = New AppUrlGlobals()
            appUrlGlobals.setWebappPath("G:/mnt/bc/mydev/work/allbinary_src/ToolsJavaLibrary/tools")
            URLGLOBALS.init(appUrlGlobals)
            Dim testString As String = ("" & """" & "super gun" & """" & " big tank " & """" & "goodgunriflegun")
            Dim replace As Replace = New Replace("gun", "abcdefghijklmnopqrstuxwxyzabcdefghijklmnopqrstuxwxyz")
            JSystem.f_out.println("Old String: " & JR.str(testString))
            testString = replace.all(testString)
            JSystem.f_out.println("New String: " & JR.str(testString))
            Dim replaceCat As Replace = New Replace("abcdefghijklmnopqrstuxwxyzabcdefghijklmnopqrstuxwxyz", stringUtil.f_EMPTY_STRING)
            testString = replaceCat.all(testString)
            JSystem.f_out.println("New String: " & JR.str(testString))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

