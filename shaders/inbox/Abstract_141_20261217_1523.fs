/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Vibrant Neon Plasma Vortex for Layer 2 Background Visual",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 3.0, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "fluidScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
#define PI 3.14159265359

vec3 pal(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float tLoop = loopProgress * 6.2831853;

  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float audioPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.25 + audioBass * 0.4;
  float angle = theta + vortexTwist * exp(-r * 1.8) + cos(tLoop) * 0.6;
  vec2 warpedUV = vec2(cos(angle), sin(angle)) * r * fluidScale;

  float v1 = sin(warpedUV.x * 2.5 + cos(tLoop));
  float v2 = sin(warpedUV.y * 2.5 + sin(tLoop));
  float v3 = sin((warpedUV.x + warpedUV.y) * 2.0 + tLoop);
  float plasma = (v1 + v2 + v3) * 0.333 + audioPulse;

  vec3 col = pal(plasma + hueShift, 
                 vec3(0.5, 0.5, 0.5),
                 vec3(0.5 * colorSaturation, 0.5 * colorSaturation, 0.5 * colorSaturation),
                 vec3(1.0, 1.0, 1.0),
                 vec3(0.0, 0.33, 0.67));

  float centerDim = smoothstep(0.0, 0.35, r);
  col *= (0.7 + 0.3 * centerDim) * glowIntensity;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
