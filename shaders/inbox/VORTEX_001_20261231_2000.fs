/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "High-velocity log-polar plasma ribbons plunge down an infinite swirling throat while emitting intense neon magnetic wakes.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uArms",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 2.0,
      "MAX": 8.0
    },
    {
      "NAME": "uSpiral",
      "TYPE": "float",
      "DEFAULT": 3.5,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.3,
      "MIN": 0.4,
      "MAX": 2.8
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uHueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));

  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float logR = log(max(r, 0.001));
  float spiralCoord = logR * uSpiral - theta * uArms - t * 2.0;
  
  float noise = sin(spiralCoord) * cos(theta * 2.0 + tCircle.x * 2.0);
  float plasma = pow(1.0 - abs(noise), 2.5);
  
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float centerPulse = smoothstep(0.8, 0.0, r) * (1.0 + audioBoost * 2.0);
  
  vec3 col = palette(logR * 0.15 + t * 0.1 + uHueShift, 
                     vec3(0.5, 0.5, 0.5), 
                     vec3(0.5, 0.5, 0.5), 
                     vec3(1.0, 1.0, 1.0), 
                     vec3(0.0, 0.33, 0.67));
  
  col *= plasma * uGlow * (1.5 + centerPulse);
  col += vec3(0.1, 0.4, 0.9) * centerPulse;
  
  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
