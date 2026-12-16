/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetryFold", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "depthRepeat", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "lineWidth", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.06 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.8, 0.2, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [0.8, 0.1, 0.9, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * 0.785398, 6.2831853);
  vec2 tCirc = vec2(cos(t), sin(t));
  
  float r = length(uv) + 0.0001;
  float phi = atan(uv.y, uv.x);
  
  // Infinite depth tunnel coordinate
  float z = (1.0 / r) + tCirc.x * 0.5;
  float zRep = fract(z * depthRepeat * 0.1 - (t / 6.2831853));
  
  // Kaleidoscopic polar folding
  float sector = 6.2831853 / symmetryFold;
  phi = mod(phi + z * twist * 0.2, sector) - sector * 0.5;
  vec2 polarP = vec2(sin(phi), cos(phi)) * r;
  
  // Sacred geometry concentric polygonal lattices
  float poly = abs(polarP.x) - (0.05 + 0.03 * sin(zRep * 6.2831853));
  float rings = abs(sin(z * 6.2831853 * 0.5)) - lineWidth;
  
  float shape = min(abs(poly), abs(rings));
  float glow = (lineWidth * 0.8) / (shape * shape * 80.0 + 0.002);
  
  vec3 col = mix(primaryColor.rgb, secondaryColor.rgb, sin(zRep * 6.2831853 + hueShift * 6.28) * 0.5 + 0.5);
  col *= glow * (1.0 + audioBass * 0.6);
  
  // Fog / vignette toward camera origin
  col *= smoothstep(0.04, 0.25, r) * smoothstep(1.3, 0.4, r);
  
  gl_FragColor = vec4(col, 1.0);
}
