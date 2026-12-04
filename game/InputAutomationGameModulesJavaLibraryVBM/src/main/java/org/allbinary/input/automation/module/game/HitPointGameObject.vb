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

    Public Class HitPointGameObject
        Inherits MeteredGameObject
        Implements HitPointGameObjectInterface
        Public f_damaged As Boolean
        Public f_closeDeath As Boolean
        Public f_HP_LABEL As String
        Public f_IS_DAMAGED_LABEL As String
        Public f_IS_CLOSE_DEATH_LABEL As String

        Private Sub jfields_HitPointGameObject()
            Me.f_damaged = False
            Me.f_closeDeath = False
            Me.f_HP_LABEL = "HP: "
            Me.f_IS_DAMAGED_LABEL = "isDamaged: "
            Me.f_IS_CLOSE_DEATH_LABEL = "isCloseDeath: "
        End Sub
    

        Public Sub New(ByVal bufferedImage As BufferedImage(), ByVal minX As Object, ByVal maxX As Object, ByVal y As Object)
            MyBase.New(bufferedImage, minX, maxX, y)
            Me.jfields_HitPointGameObject()
        
        If Me.getRatios()(bufferedImage.Length - 1).doubleValue() < 1.0F Then
            Me.setDamaged(True)
        Else
            Me.setDamaged(False)
        End If
        If Me.getRatios()(bufferedImage.Length - 1).doubleValue() > 0.25F Then
            Me.f_closeDeath = False
        Else
            Me.f_closeDeath = True
        End If
        End Sub
    

        Public Overridable Overloads Function isMoreThan(ByVal aFloat As Single) As Boolean
        If Me.getRatios()(Me.getRatios().Length - 1).doubleValue() > aFloat Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function isCloseDeath() As Boolean
        Return Me.f_closeDeath
        End Function
    

        Public Overridable Overloads Sub setCloseDeath(ByVal closeDeath As Boolean)
        Me.f_closeDeath = closeDeath
        End Sub
    

        Public Overridable Overloads Function isDamaged() As Boolean
        Return Me.f_damaged
        End Function
    

        Public Overridable Overloads Sub setDamaged(ByVal damaged As Boolean)
        Me.f_damaged = damaged
        End Sub
    

        Public Overrides Function ToString() As String
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_HP_LABEL)
        stringBuffer.append(MyBase.ToString())
        stringBuffer.append(commonSeps_.f_NEW_LINE)
        stringBuffer.append(Me.f_IS_DAMAGED_LABEL)
        stringBuffer.appendboolean(Me.isDamaged())
        stringBuffer.append(commonSeps_.f_NEW_LINE)
        stringBuffer.append(Me.f_IS_CLOSE_DEATH_LABEL)
        stringBuffer.appendboolean(Me.isCloseDeath())
        Return JR.toString(stringBuffer)
        End Function

        Private Function jimpl_HitPointGameObjectInterface_isMoreThan_1(ByVal jp0 As Single) As Boolean Implements HitPointGameObjectInterface.isMoreThan
            Return Me.isMoreThan(jp0)
        End Function

        Private Function jimpl_HitPointGameObjectInterface_isCloseDeath_2() As Boolean Implements HitPointGameObjectInterface.isCloseDeath
            Return Me.isCloseDeath()
        End Function

        Private Function jimpl_HitPointGameObjectInterface_isDamaged_3() As Boolean Implements HitPointGameObjectInterface.isDamaged
            Return Me.isDamaged()
        End Function

        Private Function jimpl_MeteredGameObjectInterface_getRatios_1() As Object() Implements MeteredGameObjectInterface.getRatios
            Return Me.getRatios()
        End Function

        Private Function jimpl_MeteredGameObjectInterface_isGood_2() As Boolean Implements MeteredGameObjectInterface.isGood
            Return Me.isGood()
        End Function

        Private Function jimpl_MeteredGameObjectInterface_isDropping_3() As Boolean Implements MeteredGameObjectInterface.isDropping
            Return Me.isDropping()
        End Function
    End Class

End Namespace

