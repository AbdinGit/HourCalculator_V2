Imports System.Reflection.Emit
Imports System.Text.RegularExpressions

Public Class Form1

    Private Property moveform As Boolean
    Private Property moveform_mouseposition As Point
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        For Each btn As Button In Panel3.Controls.OfType(Of Button)()
            If btn.Name <> "Button15" Then

                btn.BackColor = Color.FromArgb(61, 90, 241)
                Button5.BackColor = Color.Blue
            End If
        Next
        Label1.Text = "Alasgar"
        Label41.Text = "Alasgar01"
        Dim Alasgar01 As System.Collections.Specialized.StringCollection = My.Settings.Alasgar01
        If Alasgar01 IsNot Nothing Then
            Dim i As Integer = 0
            For Each ctrl As Control In Me.Controls
                If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Alasgar01.Count Then
                    ctrl.Text = Alasgar01(i)
                    i += 1
                End If
            Next
        End If
        count()
        Panel4.Hide()
        Panel5.Hide()
        Panel6.Hide()
        Panel3.Show()
        Timer1.Start()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        For Each btn As Button In Panel4.Controls.OfType(Of Button)()
            If btn.Name <> "Button16" Then

                btn.BackColor = Color.FromArgb(61, 90, 241)
                Button30.BackColor = Color.Blue
            End If
        Next
        Label1.Text = "Sevinj"
        Label41.Text = "Sevinj01"
        Dim Sevinj01 As System.Collections.Specialized.StringCollection = My.Settings.Sevinj01
        If Sevinj01 IsNot Nothing Then
            Dim i As Integer = 0
            For Each ctrl As Control In Me.Controls
                If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevinj01.Count Then
                    ctrl.Text = Sevinj01(i)
                    i += 1
                End If
            Next
        End If
        count()
        Panel3.Hide()
        Panel5.Hide()
        Panel6.Hide()
        Panel4.Show()
        Timer2.Start()

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        For Each btn As Button In Panel5.Controls.OfType(Of Button)()
            If btn.Name <> "Button31" Then

                btn.BackColor = Color.FromArgb(61, 90, 241)
                Button43.BackColor = Color.Blue
            End If
        Next
        Label1.Text = "Sevda"
        Label41.Text = "Sevda01"
        Dim Sevda01 As System.Collections.Specialized.StringCollection = My.Settings.Sevda01
        If Sevda01 IsNot Nothing Then
            Dim i As Integer = 0
            For Each ctrl As Control In Me.Controls
                If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevda01.Count Then
                    ctrl.Text = Sevda01(i)
                    i += 1
                End If
            Next
        End If
        count()
        Panel3.Hide()
        Panel4.Hide()
        Panel6.Hide()
        Panel5.Show()
        Timer3.Start()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        For Each btn As Button In Panel6.Controls.OfType(Of Button)()
            If btn.Name <> "Button44" Then

                btn.BackColor = Color.FromArgb(61, 90, 241)
                Button56.BackColor = Color.Blue
            End If
        Next
        Label1.Text = "Zarifa"
        Label41.Text = "Zarifa01"
        Dim Zarifa01 As System.Collections.Specialized.StringCollection = My.Settings.Zarifa01
        If Zarifa01 IsNot Nothing Then
            Dim i As Integer = 0
            For Each ctrl As Control In Me.Controls
                If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Zarifa01.Count Then
                    ctrl.Text = Zarifa01(i)
                    i += 1
                End If
            Next
        End If
        count()
        Panel3.Hide()
        Panel4.Hide()
        Panel5.Hide()
        Panel6.Show()
        Timer4.Start()
    End Sub

    Private Sub Panel1_MouseMove(sender As Object, e As MouseEventArgs) Handles Panel1.MouseMove
        If moveform Then

            Me.Location = Me.Location + (e.Location - moveform_mouseposition)

        End If
    End Sub

    Private Sub Panel1_MouseUp(sender As Object, e As MouseEventArgs) Handles Panel1.MouseUp
        If e.Button = MouseButtons.Left Then
            moveform = False
            Me.Cursor = Cursors.Default
        End If
    End Sub

    Private Sub Panel1_MouseDown(sender As Object, e As MouseEventArgs) Handles Panel1.MouseDown
        If e.Button = MouseButtons.Left Then
            moveform = True
            Me.Cursor = Cursors.Default
            moveform_mouseposition = e.Location
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Static decreaseWidth As Boolean = False
        Dim delta As Integer = 30 ' The amount by which to change the width and left position

        If Not decreaseWidth Then
            ' Decrease the width and move the panel to the right
            If Panel3.Width > 0 Then
                Panel3.Width -= delta
                Panel3.Left += delta
            Else
                ' Change direction when it reaches 0
                decreaseWidth = True
            End If
        Else
            ' Increase the width and move the panel to the left
            If Panel3.Width < 235 Then
                Panel3.Width += delta
                Panel3.Left -= delta
            Else
                ' Change direction when it reaches 235
                decreaseWidth = False
                Timer1.Enabled = False
            End If
        End If
    End Sub


    Private decreaseWidth As Boolean = False

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        Select Case Label41.Text
            Case "Alasgar01"
                Dim Alasgar01 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Alasgar01.Add(ctrl.Text)
                    End If
                Next

                My.Settings.Alasgar01 = Alasgar01
                My.Settings.Save()
            Case "Alasgar02"
                Dim Alasgar02 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Alasgar02.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Alasgar02 = Alasgar02
                My.Settings.Save()
            Case "Alasgar03"
                Dim Alasgar03 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Alasgar03.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Alasgar03 = Alasgar03
                My.Settings.Save()
            Case "Alasgar04"
                Dim Alasgar04 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Alasgar04.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Alasgar04 = Alasgar04
                My.Settings.Save()
            Case "Alasgar05"
                Dim Alasgar05 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Alasgar05.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Alasgar05 = Alasgar05
                My.Settings.Save()
            Case "Alasgar06"
                Dim Alasgar06 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Alasgar06.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Alasgar06 = Alasgar06
                My.Settings.Save()
            Case "Alasgar07"
                Dim Alasgar07 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Alasgar07.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Alasgar07 = Alasgar07
                My.Settings.Save()
            Case "Alasgar08"
                Dim Alasgar08 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Alasgar08.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Alasgar08 = Alasgar08
                My.Settings.Save()
            Case "Alasgar09"
                Dim Alasgar09 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Alasgar09.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Alasgar09 = Alasgar09
                My.Settings.Save()
            Case "Alasgar10"
                Dim Alasgar10 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Alasgar10.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Alasgar10 = Alasgar10
                My.Settings.Save()
            Case "Alasgar11"
                Dim Alasgar11 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Alasgar11.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Alasgar11 = Alasgar11
                My.Settings.Save()
            Case "Alasgar12"
                Dim Alasgar12 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Alasgar12.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Alasgar12 = Alasgar12
                My.Settings.Save()
        End Select
    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        Static decreaseWidth As Boolean = False
        Dim delta As Integer = 30 ' The amount by which to change the width and left position

        If Not decreaseWidth Then
            ' Decrease the width and move the panel to the right
            If Panel4.Width > 0 Then
                Panel4.Width -= delta
                Panel4.Left += delta
            Else
                ' Change direction when it reaches 0
                decreaseWidth = True
            End If
        Else
            ' Increase the width and move the panel to the left
            If Panel4.Width < 235 Then
                Panel4.Width += delta
                Panel4.Left -= delta
            Else
                ' Change direction when it reaches 235
                decreaseWidth = False
                Timer2.Enabled = False
            End If
        End If
    End Sub

    Private Sub Timer3_Tick(sender As Object, e As EventArgs) Handles Timer3.Tick
        Static decreaseWidth As Boolean = False
        Dim delta As Integer = 30 ' The amount by which to change the width and left position

        If Not decreaseWidth Then
            ' Decrease the width and move the panel to the right
            If Panel5.Width > 0 Then
                Panel5.Width -= delta
                Panel5.Left += delta
            Else
                ' Change direction when it reaches 0
                decreaseWidth = True
            End If
        Else
            ' Increase the width and move the panel to the left
            If Panel5.Width < 235 Then
                Panel5.Width += delta
                Panel5.Left -= delta
            Else
                ' Change direction when it reaches 235
                decreaseWidth = False
                Timer3.Enabled = False
            End If
        End If
    End Sub

    Private Sub Timer4_Tick(sender As Object, e As EventArgs) Handles Timer4.Tick
        Static decreaseWidth As Boolean = False
        Dim delta As Integer = 30 ' The amount by which to change the width and left position

        If Not decreaseWidth Then
            ' Decrease the width and move the panel to the right
            If Panel6.Width > 0 Then
                Panel6.Width -= delta
                Panel6.Left += delta
            Else
                ' Change direction when it reaches 0
                decreaseWidth = True
            End If
        Else
            ' Increase the width and move the panel to the left
            If Panel6.Width < 235 Then
                Panel6.Width += delta
                Panel6.Left -= delta
            Else
                ' Change direction when it reaches 235
                decreaseWidth = False
                Timer4.Enabled = False
            End If
        End If
    End Sub

    Private Sub Label40_Click(sender As Object, e As EventArgs) Handles Label40.Click
        TextBox17.Focus()
    End Sub

    Private Sub TextBox17_TextChanged(sender As Object, e As EventArgs) Handles TextBox17.TextChanged
        If TextBox17.Text = Nothing Then
            Label40.Show()
        Else
            Label40.Hide()
        End If
    End Sub

    Private Sub Button61_Click(sender As Object, e As EventArgs) Handles Button61.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub Button62_Click(sender As Object, e As EventArgs) Handles Button62.Click
        If MsgBox("Exit Program?", vbYesNo + vbInformation, "Quit") = vbYes Then
            Me.Close()
        End If
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Label1.Text = "Alasgar"
        Label41.Text = "Alasgar01"
        Button5.BackColor = Color.Blue
        Dim Alasgar01 As System.Collections.Specialized.StringCollection = My.Settings.Alasgar01
        If Alasgar01 IsNot Nothing Then
            Dim i As Integer = 0
            For Each ctrl As Control In Me.Controls
                If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Alasgar01.Count Then
                    ctrl.Text = Alasgar01(i)
                    i += 1
                End If
            Next
        End If
        count()
        Panel3.Show()
        Panel4.Hide()
        Panel5.Hide()
        Panel6.Hide()

        For Each c In Me.Controls.OfType(Of TextBox)()
            If TypeOf c Is TextBox AndAlso c.Location.X = 250 Then
                AddHandler c.TextChanged, AddressOf TextboxMinutes_TextChanged
            End If
        Next

        For Each ac In Me.Controls.OfType(Of TextBox)()
            If TypeOf ac Is TextBox AndAlso ac.Location.X = 104 Then
                AddHandler ac.TextChanged, AddressOf TextboxHours_TextChanged
            End If
        Next

        For Each btn As Button In Panel3.Controls.OfType(Of Button)()
            AddHandler btn.Click, AddressOf Panel3_Button_Click
        Next

        For Each btn As Button In Panel4.Controls.OfType(Of Button)()
            AddHandler btn.Click, AddressOf Panel4_Button_Click
        Next
        For Each btn As Button In Panel5.Controls.OfType(Of Button)()
            AddHandler btn.Click, AddressOf Panel5_Button_Click
        Next
        For Each btn As Button In Panel6.Controls.OfType(Of Button)()
            AddHandler btn.Click, AddressOf Panel6_Button_Click
        Next
    End Sub
    Private Sub Panel6_Button_Click(sender As Object, e As EventArgs)

        Dim button As Button = DirectCast(sender, Button)
        Select Case button.Text
            Case "Januari"
                Label41.Text = "Zarifa01"
                For Each btn As Button In Panel6.Controls.OfType(Of Button)()
                    If btn.Name <> "Button44" Then

                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Zarifa01 As System.Collections.Specialized.StringCollection = My.Settings.Zarifa01
                If Zarifa01 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Zarifa01.Count Then
                            ctrl.Text = Zarifa01(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Februari"
                Label41.Text = "Zarifa02"
                For Each btn As Button In Panel6.Controls.OfType(Of Button)()
                    If btn.Name <> "Button44" Then

                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Zarifa02 As System.Collections.Specialized.StringCollection = My.Settings.Zarifa02
                If Zarifa02 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Zarifa02.Count Then
                            ctrl.Text = Zarifa02(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Mars"
                Label41.Text = "Zarifa03"
                For Each btn As Button In Panel6.Controls.OfType(Of Button)()
                    If btn.Name <> "Button44" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Zarifa03 As System.Collections.Specialized.StringCollection = My.Settings.Zarifa03
                If Zarifa03 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Zarifa03.Count Then
                            ctrl.Text = Zarifa03(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "April"
                Label41.Text = "Zarifa04"
                For Each btn As Button In Panel6.Controls.OfType(Of Button)()
                    If btn.Name <> "Button44" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Zarifa04 As System.Collections.Specialized.StringCollection = My.Settings.Zarifa04
                If Zarifa04 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Zarifa04.Count Then
                            ctrl.Text = Zarifa04(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Maj"
                Label41.Text = "Zarifa05"
                For Each btn As Button In Panel6.Controls.OfType(Of Button)()
                    If btn.Name <> "Button44" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Zarifa05 As System.Collections.Specialized.StringCollection = My.Settings.Zarifa05
                If Zarifa05 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Zarifa05.Count Then
                            ctrl.Text = Zarifa05(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Juni"
                Label41.Text = "Zarifa06"
                For Each btn As Button In Panel6.Controls.OfType(Of Button)()
                    If btn.Name <> "Button44" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Zarifa06 As System.Collections.Specialized.StringCollection = My.Settings.Zarifa06
                If Zarifa06 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Zarifa06.Count Then
                            ctrl.Text = Zarifa06(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Juli"
                Label41.Text = "Zarifa07"
                For Each btn As Button In Panel6.Controls.OfType(Of Button)()
                    If btn.Name <> "Button44" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Zarifa07 As System.Collections.Specialized.StringCollection = My.Settings.Zarifa07
                If Zarifa07 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Zarifa07.Count Then
                            ctrl.Text = Zarifa07(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Augusti"
                Label41.Text = "Zarifa08"
                For Each btn As Button In Panel6.Controls.OfType(Of Button)()
                    If btn.Name <> "Button44" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Zarifa08 As System.Collections.Specialized.StringCollection = My.Settings.Zarifa08
                If Zarifa08 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Zarifa08.Count Then
                            ctrl.Text = Zarifa08(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "September"
                Label41.Text = "Zarifa09"
                For Each btn As Button In Panel6.Controls.OfType(Of Button)()
                    If btn.Name <> "Button44" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Zarifa09 As System.Collections.Specialized.StringCollection = My.Settings.Zarifa09
                If Zarifa09 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Zarifa09.Count Then
                            ctrl.Text = Zarifa09(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Oktober"
                Label41.Text = "Zarifa10"
                For Each btn As Button In Panel6.Controls.OfType(Of Button)()
                    If btn.Name <> "Button44" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Zarifa10 As System.Collections.Specialized.StringCollection = My.Settings.Zarifa10
                If Zarifa10 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Zarifa10.Count Then
                            ctrl.Text = Zarifa10(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "November"
                Label41.Text = "Zarifa11"
                For Each btn As Button In Panel6.Controls.OfType(Of Button)()
                    If btn.Name <> "Button44" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Zarifa11 As System.Collections.Specialized.StringCollection = My.Settings.Zarifa11
                If Zarifa11 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Zarifa11.Count Then
                            ctrl.Text = Zarifa11(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "December"
                Label41.Text = "Zarifa12"
                For Each btn As Button In Panel6.Controls.OfType(Of Button)()
                    If btn.Name <> "Button44" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Zarifa12 As System.Collections.Specialized.StringCollection = My.Settings.Zarifa12
                If Zarifa12 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Zarifa12.Count Then
                            ctrl.Text = Zarifa12(i)
                            i += 1
                        End If
                    Next
                End If
                count()
        End Select
        Label1.Text = "Zarifa"


    End Sub
    Private Sub Panel5_Button_Click(sender As Object, e As EventArgs)

        Dim button As Button = DirectCast(sender, Button)
        Select Case button.Text
            Case "Januari"
                Label41.Text = "Sevda01"
                For Each btn As Button In Panel5.Controls.OfType(Of Button)()
                    If btn.Name <> "Button31" Then

                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevda01 As System.Collections.Specialized.StringCollection = My.Settings.Sevda01
                If Sevda01 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevda01.Count Then
                            ctrl.Text = Sevda01(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Februari"
                Label41.Text = "Sevda02"
                For Each btn As Button In Panel5.Controls.OfType(Of Button)()
                    If btn.Name <> "Button31" Then

                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevda02 As System.Collections.Specialized.StringCollection = My.Settings.Sevda02
                If Sevda02 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevda02.Count Then
                            ctrl.Text = Sevda02(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Mars"
                Label41.Text = "Sevda03"
                For Each btn As Button In Panel5.Controls.OfType(Of Button)()
                    If btn.Name <> "Button31" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevda03 As System.Collections.Specialized.StringCollection = My.Settings.Sevda03
                If Sevda03 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevda03.Count Then
                            ctrl.Text = Sevda03(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "April"
                Label41.Text = "Sevda04"
                For Each btn As Button In Panel5.Controls.OfType(Of Button)()
                    If btn.Name <> "Button31" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevda04 As System.Collections.Specialized.StringCollection = My.Settings.Sevda04
                If Sevda04 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevda04.Count Then
                            ctrl.Text = Sevda04(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Maj"
                Label41.Text = "Sevda05"
                For Each btn As Button In Panel5.Controls.OfType(Of Button)()
                    If btn.Name <> "Button31" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevda05 As System.Collections.Specialized.StringCollection = My.Settings.Sevda05
                If Sevda05 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevda05.Count Then
                            ctrl.Text = Sevda05(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Juni"
                Label41.Text = "Sevda06"
                For Each btn As Button In Panel5.Controls.OfType(Of Button)()
                    If btn.Name <> "Button31" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevda06 As System.Collections.Specialized.StringCollection = My.Settings.Sevda06
                If Sevda06 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevda06.Count Then
                            ctrl.Text = Sevda06(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Juli"
                Label41.Text = "Sevda07"
                For Each btn As Button In Panel5.Controls.OfType(Of Button)()
                    If btn.Name <> "Button31" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevda07 As System.Collections.Specialized.StringCollection = My.Settings.Sevda07
                If Sevda07 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevda07.Count Then
                            ctrl.Text = Sevda07(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Augusti"
                Label41.Text = "Sevda08"
                For Each btn As Button In Panel5.Controls.OfType(Of Button)()
                    If btn.Name <> "Button31" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevda08 As System.Collections.Specialized.StringCollection = My.Settings.Sevda08
                If Sevda08 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevda08.Count Then
                            ctrl.Text = Sevda08(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "September"
                Label41.Text = "Sevda09"
                For Each btn As Button In Panel5.Controls.OfType(Of Button)()
                    If btn.Name <> "Button31" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevda09 As System.Collections.Specialized.StringCollection = My.Settings.Sevda09
                If Sevda09 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevda09.Count Then
                            ctrl.Text = Sevda09(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Oktober"
                Label41.Text = "Sevda10"
                For Each btn As Button In Panel5.Controls.OfType(Of Button)()
                    If btn.Name <> "Button31" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevda10 As System.Collections.Specialized.StringCollection = My.Settings.Sevda10
                If Sevda10 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevda10.Count Then
                            ctrl.Text = Sevda10(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "November"
                Label41.Text = "Sevda11"
                For Each btn As Button In Panel5.Controls.OfType(Of Button)()
                    If btn.Name <> "Button31" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevda11 As System.Collections.Specialized.StringCollection = My.Settings.Sevda11
                If Sevda11 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevda11.Count Then
                            ctrl.Text = Sevda11(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "December"
                Label41.Text = "Sevda12"
                For Each btn As Button In Panel5.Controls.OfType(Of Button)()
                    If btn.Name <> "Button31" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevda12 As System.Collections.Specialized.StringCollection = My.Settings.Sevda12
                If Sevda12 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevda12.Count Then
                            ctrl.Text = Sevda12(i)
                            i += 1
                        End If
                    Next
                End If
                count()
        End Select
        Label1.Text = "Sevda"


    End Sub
    Private Sub Panel4_Button_Click(sender As Object, e As EventArgs)
        Dim button As Button = DirectCast(sender, Button)
        Select Case button.Text
            Case "Januari"
                Label41.Text = "Sevinj01"
                For Each btn As Button In Panel4.Controls.OfType(Of Button)()
                    If btn.Name <> "Button16" Then

                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevinj01 As System.Collections.Specialized.StringCollection = My.Settings.Sevinj01
                If Sevinj01 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevinj01.Count Then
                            ctrl.Text = Sevinj01(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Februari"
                Label41.Text = "Sevinj02"
                For Each btn As Button In Panel4.Controls.OfType(Of Button)()
                    If btn.Name <> "Button16" Then

                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevinj02 As System.Collections.Specialized.StringCollection = My.Settings.Sevinj02
                If Sevinj02 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevinj02.Count Then
                            ctrl.Text = Sevinj02(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Mars"
                Label41.Text = "Sevinj03"
                For Each btn As Button In Panel4.Controls.OfType(Of Button)()
                    If btn.Name <> "Button16" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevinj03 As System.Collections.Specialized.StringCollection = My.Settings.Sevinj03
                If Sevinj03 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevinj03.Count Then
                            ctrl.Text = Sevinj03(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "April"
                Label41.Text = "Sevinj04"
                For Each btn As Button In Panel4.Controls.OfType(Of Button)()
                    If btn.Name <> "Button16" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevinj04 As System.Collections.Specialized.StringCollection = My.Settings.Sevinj04
                If Sevinj04 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevinj04.Count Then
                            ctrl.Text = Sevinj04(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Maj"
                Label41.Text = "Sevinj05"
                For Each btn As Button In Panel4.Controls.OfType(Of Button)()
                    If btn.Name <> "Button16" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevinj05 As System.Collections.Specialized.StringCollection = My.Settings.Sevinj05
                If Sevinj05 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevinj05.Count Then
                            ctrl.Text = Sevinj05(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Juni"
                Label41.Text = "Sevinj06"
                For Each btn As Button In Panel4.Controls.OfType(Of Button)()
                    If btn.Name <> "Button16" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevinj06 As System.Collections.Specialized.StringCollection = My.Settings.Sevinj06
                If Sevinj06 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevinj06.Count Then
                            ctrl.Text = Sevinj06(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Juli"
                Label41.Text = "Sevinj07"
                For Each btn As Button In Panel4.Controls.OfType(Of Button)()
                    If btn.Name <> "Button16" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevinj07 As System.Collections.Specialized.StringCollection = My.Settings.Sevinj07
                If Sevinj07 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevinj07.Count Then
                            ctrl.Text = Sevinj07(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Augusti"
                Label41.Text = "Sevinj08"
                For Each btn As Button In Panel4.Controls.OfType(Of Button)()
                    If btn.Name <> "Button16" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevinj08 As System.Collections.Specialized.StringCollection = My.Settings.Sevinj08
                If Sevinj08 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevinj08.Count Then
                            ctrl.Text = Sevinj08(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "September"
                Label41.Text = "Sevinj09"
                For Each btn As Button In Panel4.Controls.OfType(Of Button)()
                    If btn.Name <> "Button16" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevinj09 As System.Collections.Specialized.StringCollection = My.Settings.Sevinj09
                If Sevinj09 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevinj09.Count Then
                            ctrl.Text = Sevinj09(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Oktober"
                Label41.Text = "Sevinj10"
                For Each btn As Button In Panel4.Controls.OfType(Of Button)()
                    If btn.Name <> "Button16" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevinj10 As System.Collections.Specialized.StringCollection = My.Settings.Sevinj10
                If Sevinj10 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevinj10.Count Then
                            ctrl.Text = Sevinj10(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "November"
                Label41.Text = "Sevinj11"
                For Each btn As Button In Panel4.Controls.OfType(Of Button)()
                    If btn.Name <> "Button16" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevinj11 As System.Collections.Specialized.StringCollection = My.Settings.Sevinj11
                If Sevinj11 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevinj11.Count Then
                            ctrl.Text = Sevinj11(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "December"
                Label41.Text = "Sevinj12"
                For Each btn As Button In Panel4.Controls.OfType(Of Button)()
                    If btn.Name <> "Button16" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Sevinj12 As System.Collections.Specialized.StringCollection = My.Settings.Sevinj12
                If Sevinj12 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Sevinj12.Count Then
                            ctrl.Text = Sevinj12(i)
                            i += 1
                        End If
                    Next
                End If
                count()
        End Select
        Label1.Text = "Sevinj"

    End Sub
    Private Sub Panel3_Button_Click(sender As Object, e As EventArgs)

        Dim button As Button = DirectCast(sender, Button)
        Select Case button.Text
            Case "Januari"
                Label41.Text = "Alasgar01"
                For Each btn As Button In Panel3.Controls.OfType(Of Button)()
                    If btn.Name <> "Button15" Then

                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Alasgar01 As System.Collections.Specialized.StringCollection = My.Settings.Alasgar01
                If Alasgar01 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Alasgar01.Count Then
                            ctrl.Text = Alasgar01(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Februari"
                Label41.Text = "Alasgar02"
                For Each btn As Button In Panel3.Controls.OfType(Of Button)()
                    If btn.Name <> "Button15" Then

                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Alasgar02 As System.Collections.Specialized.StringCollection = My.Settings.Alasgar02
                If Alasgar02 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Alasgar02.Count Then
                            ctrl.Text = Alasgar02(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Mars"
                Label41.Text = "Alasgar03"
                For Each btn As Button In Panel3.Controls.OfType(Of Button)()
                    If btn.Name <> "Button15" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Alasgar03 As System.Collections.Specialized.StringCollection = My.Settings.Alasgar03
                If Alasgar03 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Alasgar03.Count Then
                            ctrl.Text = Alasgar03(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "April"
                Label41.Text = "Alasgar04"
                For Each btn As Button In Panel3.Controls.OfType(Of Button)()
                    If btn.Name <> "Button15" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Alasgar04 As System.Collections.Specialized.StringCollection = My.Settings.Alasgar04
                If Alasgar04 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Alasgar04.Count Then
                            ctrl.Text = Alasgar04(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Maj"
                Label41.Text = "Alasgar05"
                For Each btn As Button In Panel3.Controls.OfType(Of Button)()
                    If btn.Name <> "Button15" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Alasgar05 As System.Collections.Specialized.StringCollection = My.Settings.Alasgar05
                If Alasgar05 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Alasgar05.Count Then
                            ctrl.Text = Alasgar05(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Juni"
                Label41.Text = "Alasgar06"
                For Each btn As Button In Panel3.Controls.OfType(Of Button)()
                    If btn.Name <> "Button15" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Alasgar06 As System.Collections.Specialized.StringCollection = My.Settings.Alasgar06
                If Alasgar06 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Alasgar06.Count Then
                            ctrl.Text = Alasgar06(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Juli"
                Label41.Text = "Alasgar07"
                For Each btn As Button In Panel3.Controls.OfType(Of Button)()
                    If btn.Name <> "Button15" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Alasgar07 As System.Collections.Specialized.StringCollection = My.Settings.Alasgar07
                If Alasgar07 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Alasgar07.Count Then
                            ctrl.Text = Alasgar07(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Augusti"
                Label41.Text = "Alasgar08"
                For Each btn As Button In Panel3.Controls.OfType(Of Button)()
                    If btn.Name <> "Button15" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Alasgar08 As System.Collections.Specialized.StringCollection = My.Settings.Alasgar08
                If Alasgar08 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Alasgar08.Count Then
                            ctrl.Text = Alasgar08(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "September"
                Label41.Text = "Alasgar09"
                For Each btn As Button In Panel3.Controls.OfType(Of Button)()
                    If btn.Name <> "Button15" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Alasgar09 As System.Collections.Specialized.StringCollection = My.Settings.Alasgar09
                If Alasgar09 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Alasgar09.Count Then
                            ctrl.Text = Alasgar09(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "Oktober"
                Label41.Text = "Alasgar10"
                For Each btn As Button In Panel3.Controls.OfType(Of Button)()
                    If btn.Name <> "Button15" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Alasgar10 As System.Collections.Specialized.StringCollection = My.Settings.Alasgar10
                If Alasgar10 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Alasgar10.Count Then
                            ctrl.Text = Alasgar10(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "November"
                Label41.Text = "Alasgar11"
                For Each btn As Button In Panel3.Controls.OfType(Of Button)()
                    If btn.Name <> "Button15" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Alasgar11 As System.Collections.Specialized.StringCollection = My.Settings.Alasgar11
                If Alasgar11 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Alasgar11.Count Then
                            ctrl.Text = Alasgar11(i)
                            i += 1
                        End If
                    Next
                End If
                count()
            Case "December"
                Label41.Text = "Alasgar12"
                For Each btn As Button In Panel3.Controls.OfType(Of Button)()
                    If btn.Name <> "Button15" Then
                        btn.BackColor = Color.FromArgb(61, 90, 241)
                        button.BackColor = Color.Blue
                    End If
                Next
                Dim Alasgar12 As System.Collections.Specialized.StringCollection = My.Settings.Alasgar12
                If Alasgar12 IsNot Nothing Then
                    Dim i As Integer = 0
                    For Each ctrl As Control In Me.Controls
                        If (TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox) AndAlso i < Alasgar12.Count Then
                            ctrl.Text = Alasgar12(i)
                            i += 1
                        End If
                    Next
                End If
                count()
        End Select
        Label1.Text = "Alasgar"
    End Sub
    Private Sub TextboxMinutes_TextChanged(sender As Object, e As EventArgs)
        Dim TextboxMinutes = DirectCast(sender, TextBox)
        If Not Regex.Match(TextboxMinutes.Text, "^[0-9]*$", RegexOptions.IgnoreCase).Success Then
            MessageBox.Show("Du kan skriva bara siffror", "Bara siffror")
            TextboxMinutes.Text = ""
        End If
        If Val(TextboxMinutes.Text) >= "60" Then
            MessageBox.Show("Du kan inte skriva 60 minuter i detta fält. Om du vill skriva 1 timme skriv istället i tim fältet", "Högst 59 minuter")
            TextboxMinutes.Text = ""
        End If

    End Sub

    Private Sub TextboxHours_TextChanged(sender As Object, e As EventArgs)
        Dim textBoxPanel7 = DirectCast(sender, TextBox)
        If Not Regex.Match(textBoxPanel7.Text, "^[0-9]*$", RegexOptions.IgnoreCase).Success Then
            MessageBox.Show("Du kan skriva bara siffror", "Bara siffror")
            textBoxPanel7.Text = ""
        End If
        If Val(textBoxPanel7.Text) >= "25" Then
            MessageBox.Show("Anställd kan inte jobba mer än 24 timmar på samma dag", "Högst arbetstid")
            textBoxPanel7.Text = ""
        End If
    End Sub
    Private Sub Button58_Click(sender As Object, e As EventArgs) Handles Button58.Click
        count()
    End Sub

    Private Sub Button59_Click(sender As Object, e As EventArgs) Handles Button59.Click
        For Each cb In Me.Controls.OfType(Of ComboBox)()
            If TextBox17.Text.Trim.Length > 0 Then
                cb.Items.Add(TextBox17.Text)
            End If
        Next
        TextBox17.Text = ""
    End Sub

    Private Sub Button57_Click(sender As Object, e As EventArgs) Handles Button57.Click
        For Each cb In Me.Controls.OfType(Of ComboBox)()
            If cb.Items.Count >= 1 Then
                cb.Items.RemoveAt(cb.Items.Count - 1)
            End If
        Next
        TextBox17.Text = ""
    End Sub

    Private Sub Button60_Click(sender As Object, e As EventArgs) Handles Button60.Click
        If MsgBox("Delete all the data?", vbYesNo + vbInformation, "Delete") = vbYes Then
            For Each rensa1 As TextBox In Me.Controls.OfType(Of TextBox)()
                rensa1.Text = ""
                Label38.Text = "0"
                Label39.Text = "0"
            Next
        End If
    End Sub
    Private Sub count()
        Dim TotMins, hours, minutes, t As Integer
        For Each tb In Me.Controls.OfType(Of TextBox)()
            If TypeOf tb Is TextBox AndAlso tb.Location.X = 250 Then
                TotMins += Val(tb.Text)
            End If
        Next


        hours = Math.Floor(TotMins / 60)
        minutes = TotMins Mod 60

        For Each ts In Me.Controls.OfType(Of TextBox)()
            If TypeOf ts Is TextBox AndAlso ts.Location.X = 104 Then
                t += Val(ts.Text)
            End If
        Next


        Label39.Text = minutes
        Label38.Text = hours + t
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        Select Case Label41.Text
            Case "Sevinj01"
                Dim Sevinj01 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevinj01.Add(ctrl.Text)
                    End If
                Next

                My.Settings.Sevinj01 = Sevinj01
                My.Settings.Save()
            Case "Sevinj02"
                Dim Sevinj02 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevinj02.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Sevinj02 = Sevinj02
                My.Settings.Save()
            Case "Sevinj03"
                Dim Sevinj03 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevinj03.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Sevinj03 = Sevinj03
                My.Settings.Save()
            Case "Sevinj04"
                Dim Sevinj04 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevinj04.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Sevinj04 = Sevinj04
                My.Settings.Save()
            Case "Sevinj05"
                Dim Sevinj05 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevinj05.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Sevinj05 = Sevinj05
                My.Settings.Save()
            Case "Sevinj06"
                Dim Sevinj06 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevinj06.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Sevinj06 = Sevinj06
                My.Settings.Save()
            Case "Sevinj07"
                Dim Sevinj07 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevinj07.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Sevinj07 = Sevinj07
                My.Settings.Save()
            Case "Sevinj08"
                Dim Sevinj08 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevinj08.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Sevinj08 = Sevinj08
                My.Settings.Save()
            Case "Sevinj09"
                Dim Sevinj09 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevinj09.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Sevinj09 = Sevinj09
                My.Settings.Save()
            Case "Sevinj10"
                Dim Sevinj10 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevinj10.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Sevinj10 = Sevinj10
                My.Settings.Save()
            Case "Sevinj11"
                Dim Sevinj11 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevinj11.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Sevinj11 = Sevinj11
                My.Settings.Save()
            Case "Sevinj12"
                Dim Sevinj12 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevinj12.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Sevinj12 = Sevinj12
                My.Settings.Save()
        End Select
    End Sub

    Private Sub Button31_Click(sender As Object, e As EventArgs) Handles Button31.Click
        Select Case Label41.Text
            Case "Sevda01"
                Dim Sevda01 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevda01.Add(ctrl.Text)
                    End If
                Next

                My.Settings.Sevda01 = Sevda01
                My.Settings.Save()
            Case "Sevda02"
                Dim Sevda02 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevda02.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Sevda02 = Sevda02
                My.Settings.Save()
            Case "Sevda03"
                Dim Sevda03 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevda03.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Sevda03 = Sevda03
                My.Settings.Save()
            Case "Sevda04"
                Dim Sevda04 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevda04.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Sevda04 = Sevda04
                My.Settings.Save()
            Case "Sevda05"
                Dim Sevda05 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevda05.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Sevda05 = Sevda05
                My.Settings.Save()
            Case "Sevda06"
                Dim Sevda06 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevda06.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Sevda06 = Sevda06
                My.Settings.Save()
            Case "Sevda07"
                Dim Sevda07 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevda07.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Sevda07 = Sevda07
                My.Settings.Save()
            Case "Sevda08"
                Dim Sevda08 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevda08.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Sevda08 = Sevda08
                My.Settings.Save()
            Case "Sevda09"
                Dim Sevda09 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevda09.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Sevda09 = Sevda09
                My.Settings.Save()
            Case "Sevda10"
                Dim Sevda10 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevda10.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Sevda10 = Sevda10
                My.Settings.Save()
            Case "Sevda11"
                Dim Sevda11 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevda11.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Sevda11 = Sevda11
                My.Settings.Save()
            Case "Sevda12"
                Dim Sevda12 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Sevda12.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Sevda12 = Sevda12
                My.Settings.Save()
        End Select
    End Sub

    Private Sub Button44_Click(sender As Object, e As EventArgs) Handles Button44.Click
        Select Case Label41.Text
            Case "Zarifa01"
                Dim Zarifa01 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Zarifa01.Add(ctrl.Text)
                    End If
                Next

                My.Settings.Zarifa01 = Zarifa01
                My.Settings.Save()
            Case "Zarifa02"
                Dim Zarifa02 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Zarifa02.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Zarifa02 = Zarifa02
                My.Settings.Save()
            Case "Zarifa03"
                Dim Zarifa03 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Zarifa03.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Zarifa03 = Zarifa03
                My.Settings.Save()
            Case "Zarifa04"
                Dim Zarifa04 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Zarifa04.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Zarifa04 = Zarifa04
                My.Settings.Save()
            Case "Zarifa05"
                Dim Zarifa05 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Zarifa05.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Zarifa05 = Zarifa05
                My.Settings.Save()
            Case "Zarifa06"
                Dim Zarifa06 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Zarifa06.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Zarifa06 = Zarifa06
                My.Settings.Save()
            Case "Zarifa07"
                Dim Zarifa07 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Zarifa07.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Zarifa07 = Zarifa07
                My.Settings.Save()
            Case "Zarifa08"
                Dim Zarifa08 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Zarifa08.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Zarifa08 = Zarifa08
                My.Settings.Save()
            Case "Zarifa09"
                Dim Zarifa09 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Zarifa09.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Zarifa09 = Zarifa09
                My.Settings.Save()
            Case "Zarifa10"
                Dim Zarifa10 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Zarifa10.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Zarifa10 = Zarifa10
                My.Settings.Save()
            Case "Zarifa11"
                Dim Zarifa11 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Zarifa11.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Zarifa11 = Zarifa11
                My.Settings.Save()
            Case "Zarifa12"
                Dim Zarifa12 As New System.Collections.Specialized.StringCollection
                For Each ctrl As Control In Me.Controls
                    If TypeOf ctrl Is TextBox Or TypeOf ctrl Is ComboBox Then
                        Zarifa12.Add(ctrl.Text)
                    End If
                Next


                My.Settings.Zarifa12 = Zarifa12
                My.Settings.Save()
        End Select
    End Sub

End Class
