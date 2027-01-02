/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Fast domain-warped FBM height gradients compute analytical 2.5D surface normals for Y2K liquid mercury slime.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "reflection",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
float noise(vec2 p) {
  return sin(p.x) * cos(p.y);
}

float fbm(vec2 p) {
  float f = 0.0;
  float amp = 0.5;
  for (int i = 0; i < 4; i++) {
    f += amp * noise(p);
    p *= 2.0;
    amp *= 0.5;
  }
  return f;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= scale;
  float t = mod(TIME * speed, 8.0) * 0.785398;
  
  vec2 q = uv + vec2(fbm(uv + t), fbm(uv - t));
  float f = fbm(q + t * 0.5);
  
  vec2 eps = vec2(0.01, 0.0);
  float nx = fbm(q + eps) - fbm(q - eps);
  float ny = fbm(q + eps.yx) - fbm(q - eps.yx);
  vec3 normal = normalize(vec3(nx, ny, 0.2));
  
  vec3 lightDir = normalize(vec3(sin(t), cos(t), 1.0));
  float diff = max(dot(normal, lightDir), 0.0);
  vec3 refl = reflect(-lightDir, normal);
  float spec = pow(max(dot(refl, vec3(0.0, 0.0, 1.0)), 0.0), 16.0) * reflection;
  
  vec3 chromeColor = vec3(0.5) + 0.5 * cos(hueShift * 6.2831853 + vec3(0.0, 2.0, 4.0) + f * 4.0);
  vec3 col = chromeColor * (diff * 0.6 + spec) + vec3(spec * 0.8);
  
  gl_FragColor = vec4(col, 1.0);
}
