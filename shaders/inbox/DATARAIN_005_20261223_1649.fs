/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Procedural digital data rain stream with vertical pixel bars and glowing heads.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uColumns",
      "TYPE": "float",
      "DEFAULT": 48.0,
      "MIN": 16.0,
      "MAX": 96.0
    },
    {
      "NAME": "uTailLength",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.1,
      "MAX": 0.8
    },
    {
      "NAME": "uDensity",
      "TYPE": "float",
      "DEFAULT": 0.65,
      "MIN": 0.1,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioHigh",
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
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec3 col = vec3(0.0);
    float audioH = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    float colID = floor((uv.x + 0.5) * uColumns);
    float randomVal = fract(sin(colID * 12.9898) * 43758.5453);
    
    if (randomVal < uDensity) {
        float speed = 1.0 + randomVal * 3.0;
        float yPos = fract(uv.y - t * speed * 0.5);
        
        float tail = smoothstep(uTailLength, 0.0, yPos);
        float head = smoothstep(0.02, 0.0, abs(yPos));
        
        vec3 streamCol = mix(vec3(0.0, 0.8, 0.4), vec3(0.0, 1.0, 0.8), tail);
        streamCol = mix(streamCol, vec3(1.0, 1.0, 1.0), head);
        
        col = streamCol * (tail + head * 2.0) * (1.0 + audioH * 2.0);
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
