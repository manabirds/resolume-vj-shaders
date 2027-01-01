/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "A supermassive black hole event horizon bends glowing accretion disk light into a bright fiery ring.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uRadius",
      "TYPE": "float",
      "DEFAULT": 0.28,
      "MIN": 0.1,
      "MAX": 0.5
    },
    {
      "NAME": "uSwirl",
      "TYPE": "float",
      "DEFAULT": 1.8,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uCorona",
      "TYPE": "float",
      "DEFAULT": 7.5,
      "MIN": 2.0,
      "MAX": 20.0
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
  float t = mod(TIME * uSpeed, 8.0);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  vec3 col = vec3(0.0);
  
  // Event horizon mask
  float horizon = smoothstep(uRadius, uRadius + 0.02, r);
  
  if (horizon > 0.001) {
    float audioFlare = 1.0 + pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 1.5;
    float diskDist = abs(r - uRadius);
    float coronaGlow = exp(-diskDist * uCorona) * audioFlare;
    
    theta += uSwirl / max(r, 0.05) - t * 2.0;
    float filament = 0.5 + 0.5 * sin(theta * 6.0 + r * 10.0);
    
    col = mix(vec3(1.0, 0.6, 0.1), vec3(0.0, 0.8, 1.0), filament) * coronaGlow * 2.0;
  }
  
  col *= horizon;
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
