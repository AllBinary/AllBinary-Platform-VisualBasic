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

    Public Class ColorsView
        Implements DomNodeInterface
        Public f_commonPhoneStrings As CommonPhoneStrings
        Public f_HEXRADIX As Integer
        Public f_MAX As Integer
        Public f_delta As Integer

        Private Sub jfields_ColorsView()
            Me.f_commonPhoneStrings = CommonPhoneStrings.getInstance()
            Me.f_HEXRADIX = 16
            Me.f_MAX = 255
            Me.f_delta = 20
        End Sub
    

        Public Sub New()
            Me.jfields_ColorsView()
        End Sub
    

        Public Overridable Overloads Function getColorNode(ByVal document_ As Document, ByVal redIndex As Integer, ByVal greenIndex As Integer, ByVal blueIndex As Integer) As Node
        Dim hexColorStringBuffer As StringMaker = New StringMaker()
        If redIndex < Me.f_HEXRADIX Then
            hexColorStringBuffer.append(Me.f_commonPhoneStrings.f_ZERO)
        End If
        hexColorStringBuffer.append(JInteger.toString(redIndex, Me.f_HEXRADIX))
        If greenIndex < Me.f_HEXRADIX Then
            hexColorStringBuffer.append(Me.f_commonPhoneStrings.f_ZERO)
        End If
        hexColorStringBuffer.append(JInteger.toString(greenIndex, Me.f_HEXRADIX))
        If blueIndex < Me.f_HEXRADIX Then
            hexColorStringBuffer.append(Me.f_commonPhoneStrings.f_ZERO)
        End If
        hexColorStringBuffer.append(JInteger.toString(blueIndex, Me.f_HEXRADIX))
        Dim colorNode As Node = ModDomHelper.createNameValueNodes(document_, ColorData.getInstance().f_NAME, JR.toString(hexColorStringBuffer))
        Return colorNode
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = ModDomHelper.createNameValueNodes(document_, ColorsData.getInstance().f_NAME, "RGB Colors In Hex")
        Dim blackNode As Node = ModDomHelper.createNameValueNodes(document_, ColorData.getInstance().f_NAME, "000000")
        node_.appendChild(blackNode)
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_MAX
            Dim hexColorStringBuffer As StringMaker = New StringMaker()
            If index < Me.f_HEXRADIX Then
                hexColorStringBuffer.append(Me.f_commonPhoneStrings.f_ZERO)
            End If
            hexColorStringBuffer.append(JInteger.toString(index, Me.f_HEXRADIX))
            If index < Me.f_HEXRADIX Then
                hexColorStringBuffer.append(Me.f_commonPhoneStrings.f_ZERO)
            End If
            hexColorStringBuffer.append(JInteger.toString(index, Me.f_HEXRADIX))
            If index < Me.f_HEXRADIX Then
                hexColorStringBuffer.append(Me.f_commonPhoneStrings.f_ZERO)
            End If
            hexColorStringBuffer.append(JInteger.toString(index, Me.f_HEXRADIX))
            Dim colorNode As Node = ModDomHelper.createNameValueNodes(document_, ColorData.getInstance().f_NAME, JR.toString(hexColorStringBuffer))
            node_.appendChild(colorNode)
        jcontinue1:
            index = index + Me.f_delta
        Loop
        End If
        jbreak1:
        Dim whiteNode As Node = ModDomHelper.createNameValueNodes(document_, ColorData.getInstance().f_NAME, "FFFFFF")
        node_.appendChild(whiteNode)
        If True Then
        Dim blueIndex As Integer = Me.f_MAX \ 2
        Do While blueIndex < Me.f_MAX
            If True Then
            Dim greenIndex As Integer = 0
            Do While greenIndex < (Me.f_MAX \ 2)
                If True Then
                Dim redIndex As Integer = 0
                Do While redIndex < (Me.f_MAX \ 2)
                    node_.appendChild(Me.getColorNode(document_, redIndex, greenIndex, blueIndex))
                jcontinue4:
                    redIndex = redIndex + Me.f_delta
                Loop
                End If
                jbreak4:
            jcontinue3:
                greenIndex = greenIndex + Me.f_delta
            Loop
            End If
            jbreak3:
        jcontinue2:
            blueIndex = blueIndex + Me.f_delta
        Loop
        End If
        jbreak2:
        If True Then
        Dim redIndex As Integer = Me.f_MAX \ 2
        Do While redIndex < Me.f_MAX
            If True Then
            Dim greenIndex As Integer = 0
            Do While greenIndex < (Me.f_MAX \ 2)
                If True Then
                Dim blueIndex As Integer = 0
                Do While blueIndex < (Me.f_MAX \ 2)
                    node_.appendChild(Me.getColorNode(document_, redIndex, greenIndex, blueIndex))
                jcontinue7:
                    blueIndex = blueIndex + Me.f_delta
                Loop
                End If
                jbreak7:
            jcontinue6:
                greenIndex = greenIndex + Me.f_delta
            Loop
            End If
            jbreak6:
        jcontinue5:
            redIndex = redIndex + Me.f_delta
        Loop
        End If
        jbreak5:
        If True Then
        Dim greenIndex As Integer = Me.f_MAX \ 2
        Do While greenIndex < Me.f_MAX
            If True Then
            Dim redIndex As Integer = 0
            Do While redIndex < (Me.f_MAX \ 2)
                If True Then
                Dim blueIndex As Integer = 0
                Do While blueIndex < (Me.f_MAX \ 2)
                    node_.appendChild(Me.getColorNode(document_, redIndex, greenIndex, blueIndex))
                jcontinue10:
                    blueIndex = blueIndex + Me.f_delta
                Loop
                End If
                jbreak10:
            jcontinue9:
                redIndex = redIndex + Me.f_delta
            Loop
            End If
            jbreak9:
        jcontinue8:
            greenIndex = greenIndex + Me.f_delta
        Loop
        End If
        jbreak8:
        If True Then
        Dim greenIndex As Integer = 0
        Do While greenIndex < Me.f_MAX
            If True Then
            Dim redIndex As Integer = 0
            Do While redIndex < Me.f_MAX
                If True Then
                Dim blueIndex As Integer = 0
                Do While blueIndex < Me.f_MAX
                    node_.appendChild(Me.getColorNode(document_, redIndex, greenIndex, blueIndex))
                jcontinue13:
                    blueIndex = blueIndex + (2 * Me.f_delta)
                Loop
                End If
                jbreak13:
            jcontinue12:
                redIndex = redIndex + (2 * Me.f_delta)
            Loop
            End If
            jbreak12:
        jcontinue11:
            greenIndex = greenIndex + (2 * Me.f_delta)
        Loop
        End If
        jbreak11:
        Return node_
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

