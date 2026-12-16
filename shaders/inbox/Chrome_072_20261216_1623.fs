/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Futuristic Y2K Liquid Chrome & Iridescent Mercury Slime",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "fluidScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float field(vec2 p, float t) {
  vec2 c = p;
  float f = 0.0;
  for (int i = 0; i < 4; i++) {
    c = p + vec2(cos(t + c.y), sin(t + c.x));
    f += sin(c.x + c.y) / float(i + 1);
  }
  return f;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float loopT = mod(TIME * speed, 8.0) / 8.0 * tau;
  
  vec2 p = uv * fluidScale;
  float e = 0.01;
  float f0 = field(p, loopT);
  float fx = field(p + vec2(e, 0.0), loopT);
  float fy = field(p + vec2(0.0, e), loopT);
  
  vec3 norm = normalize(vec3((fx - f0) / e, (fy - f0) / e, 0.5));
  vec3 view = vec3(0.0, 0.0, 1.0);
  vec3 light = normalize(vec3(cos(loopT), sin(loopT), 1.0));
  
  float diff = max(0.0, dot(norm, light));
  float fresnel = pow(1.0 - max(0.0, dot(norm, view)), 3.0);
  float spec = pow(diff, 16.0) * specularGlow;
  
  vec3 rainbow = hsv2rgb(vec3(fract(f0 * 0.2 + hueShift + fresnel * iridescence), 0.8, 1.0));
  vec3 col = mix(vec3(0.1), vec3(0.9), diff) + rainbow * fresnel + vec3(spec);
  col += audioBass * 0.2;
  
  gl_FragColor = vec4(col, 1.0);
}
