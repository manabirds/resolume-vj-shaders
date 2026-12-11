/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "warpScale", "TYPE": "float", "DEFAULT": 2.8, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "fluidTurbulence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }
  ]
}*/
vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.00, 0.33, 0.67) + hueShift;
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float theta = tLoop * 6.2831853;
  vec2 tCircle = vec2(cos(theta), sin(theta));
  float audioPulse = 0.5 + audioBass * 0.8 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * 0.3;

  float r = length(uv);
  float phi = atan(uv.y, uv.x);
  
  // Seamless swirling vortex coordinate
  float angleMod = phi + vortexTwist * exp(-r * 1.5) + tCircle.x * 0.4;
  vec2 p = vec2(r * cos(angleMod), r * sin(angleMod)) * warpScale;

  // Domain warp layer 1
  vec2 q = vec2(
    sin(p.x + tCircle.x + p.y * fluidTurbulence),
    cos(p.y + tCircle.y - p.x * fluidTurbulence)
  );

  // Domain warp layer 2
  vec2 warp = vec2(
    sin(q.x * 2.2 + tCircle.y * 1.5 + audioPulse * 0.2),
    cos(q.y * 2.2 + tCircle.x * 1.5)
  );
  
  vec2 finalPos = p + warp * 1.4;
  float flow = sin(finalPos.x * 1.8 + sin(finalPos.y * 1.8));
  float flow2 = cos(finalPos.y * 2.5 + sin(finalPos.x * 1.3));
  float pattern = 0.5 + 0.5 * (flow * flow2);

  vec3 col = palette(pattern + r * 0.4 + tLoop);
  col *= (1.2 + 0.5 * sin(finalPos.x + tCircle.x));
  col = mix(col, vec3(col.b, col.r, col.g), 0.2);
  col = pow(col, vec3(1.1 / colorSaturation));
  col *= smoothstep(2.5, 0.2, r); // soft outer vignette

  gl_FragColor = vec4(col, 1.0);
}
