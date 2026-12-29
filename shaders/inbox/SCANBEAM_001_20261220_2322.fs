/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uBeamCount",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 1.0,
      "MAX": 16.0
    },
    {
      "NAME": "uSpread",
      "TYPE": "float",
      "DEFAULT": 0.65,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uSharpness",
      "TYPE": "float",
      "DEFAULT": 18.0,
      "MIN": 4.0,
      "MAX": 40.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed * 0.5, 8.0) * 0.785398;
  vec2 tCircle = vec2(cos(t), sin(t));
  
  vec3 col = vec3(0.0);
  float audioBoost = 1.0 + pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 1.5;
  
  for(float i = 0.0; i < 16.0; i++) {
    if(i >= uBeamCount) break;
    float angle = (i / uBeamCount) * 3.14159265 + tCircle.x * 0.2;
    vec2 dir = vec2(cos(angle), sin(angle));
    float d = dot(uv, dir);
    vec2 perp = uv - dir * d;
    float dist = length(perp);
    
    float phasePos = sin(TIME * (uSpeed + i * 0.2) + i * 1.5) * uSpread;
    float beam = smoothstep(0.05 / uSharpness, 0.0, abs(d - phasePos));
    beam *= smoothstep(0.8, 0.1, dist);
    
    vec3 beamCol = mix(vec3(0.1, 0.8, 1.0), vec3(1.0, 0.2, 0.6), sin(i + TIME) * 0.5 + 0.5);
    col += beamCol * beam * uSharpness * 0.15 * audioBoost;
  }
  
  col = (1.0 - exp(-col * 1.3));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
