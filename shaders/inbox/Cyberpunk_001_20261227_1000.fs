/*{
  "ISFVSN": "2.0",
  "TYPE": "FESTIVAL_SOURCE",
  "DESCRIPTION": "Massive volumetric neon festival gates blast relentlessly forward above a glossy horizon reflection plane, framed by wide symmetrical laser fans designed for high-impact mainstage LED walls.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 6.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.1,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed * 0.125, 1.0);
  float t = loopProgress * 6.2831853;
  
  float kick = shapeAudio(uAudioLow);
  vec2 st = abs(uv);
  
  float gate = max(st.x * 1.5, st.y * 1.2);
  float tunnel = mod(gate * uScale - t * 2.0, 1.0);
  float gateLine = smoothstep(0.08, 0.0, abs(tunnel - 0.5));
  
  float laserAngle = atan(uv.y, abs(uv.x));
  float lasers = pow(abs(sin(laserAngle * 12.0 + t * 3.0)), 15.0) * smoothstep(0.5, 0.0, length(uv));
  
  vec3 neonPink = vec3(1.0, 0.05, 0.6);
  vec3 neonCyan = vec3(0.0, 0.9, 1.0);
  
  vec3 col = neonPink * gateLine * (1.0 + kick * 2.5) * uGlow;
  col += neonCyan * lasers * 2.0;
  
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
