/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Razor-sharp sweeping laser scan beams emit stretched volumetric light streaks across a dark stage background.",
  "INPUTS": [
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
    
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 16; i++) {
        if (float(i) >= uBeamCount) break;
        float fi = float(i);
        float angle = fi * 0.4 + sin(t + fi) * uSpread;
        vec2 dir = vec2(cos(angle), sin(angle));
        
        float dist = abs(dot(uv, vec2(-dir.y, dir.x)));
        float beam = exp(-dist * uSharpness) * (0.5 + 0.5 * sin(t * 3.0 + fi));
        
        vec3 laserCol = mix(vec3(0.0, 1.0, 0.6), vec3(0.2, 0.5, 1.0), fi / uBeamCount);
        col += laserCol * beam * (1.0 + audio * 2.0);
    }
    
    col = col / (col + vec3(1.0));
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
