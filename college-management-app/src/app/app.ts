// import { Component} from '@angular/core';
// @Component({
//   // imports: [RouterOutlet],
//   selector: 'app-root',
//   template: `<h1 class="bg-danger">Welcome to {{ name }}</h1>
//     <p>
//       Lorem ipsum dolor sit amet consectetur adipisicing elit. Quod possimus necessitatibus
//       architecto ea deserunt deleniti molestiae fugit voluptate repellat explicabo. Enim ipsam modi
//       laudantium nobis voluptates rem doloremque nesciunt odio.
//     </p>`,
//   styles: [],
// })
// export class App {
//   name = 'home';
// }
import { Component } from '@angular/core';
import { Students } from './pages/students/students';

@Component({
  imports: [Students],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  name = 'Home';
}
