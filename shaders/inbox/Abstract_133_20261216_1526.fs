/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "swirlDensity", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "glowPower", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * 0.785398, 6.2831853);
  vec2 tCirc = vec2(cos(t), sin(t));
  
  float r = length(uv);
  float angle = atan(uv.y, uv.x);
  
  // Dynamic rotational warp
  vec2 p = uv * swirlDensity;
  p += vec2(sin(r * 4.0 - tCirc.x * 2.0), cos(r * 4.0 - tCirc.y * 2.0)) * warpStrength;
  
  // Iterative plasma domain warping
  float v1 = sin(p.x * 2.0 + tCirc.y * 1.5);
  float v2 = sin(p.y * 2.0 + tCirc.x * 1.5);
  float v3 = sin((p.x + p.y) * 1.8 + tCirc.x * 2.2);
  float v4 = sin(length(p) * 2.2 - tCirc.y * 3.0);
  
  float plasma = (v1 + v2 + v3 + v4) * 0.25;
  
  // Audio reactive swirl boost
  plasma += audioBass * 0.3 * sin(angle * 6.0 + t * 2.0);
  
  // Vivid high-saturation psychedelic coloring
  vec3 col = 0.5 + 0.5 * cos(plasma * 6.2831853 + vec3(0.0, 2.094, 4.188) + hueShift * 6.2831853);
  col = mix(vec3(dot(col, vec3(0.333))), col, saturation);
  col *= (plasma + 0.8) * glowPower;
  
  // Deep vignette at edges to keep visuals grounded
  col *= smoothstep(1.5, 0.4, r);
  
  gl_FragColor = vec4(col, 1.0);
}
