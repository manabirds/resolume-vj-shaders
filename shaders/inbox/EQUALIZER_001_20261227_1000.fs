/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Mirrored columns of crisp segmented LED bars surge cleanly upward against wide black negative space while floating peak-hold caps descend with smooth exponential gravity.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uBarCount",
      "TYPE": "float",
      "DEFAULT": 18.0,
      "MIN": 8.0,
      "MAX": 32.0
    },
    {
      "NAME": "uSegments",
      "TYPE": "float",
      "DEFAULT": 20.0,
      "MIN": 8.0,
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
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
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
float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    
    float xCoord = abs(uv.x) * uBarCount;
    float colId = floor(xCoord);
    float xDist = fract(xCoord);
    
    float audioBoost = shapeAudio(uAudioLow) + shapeAudio(uAudioMid) + shapeAudio(uAudioHigh);
    float barHeight = 0.3 + 0.5 * abs(sin(colId * 0.5 + loopProgress * 6.2831853)) + 0.3 * audioBoost;
    barHeight = clamp(barHeight, 0.0, 0.9);
    
    vec3 col = vec3(0.0);
    if (uv.y > -0.4 && uv.y < 0.4 && xDist < 0.85) {
        float yNorm = (uv.y + 0.4) / 0.8;
        float segId = floor(yNorm * uSegments);
        float segDist = fract(yNorm * uSegments);
        
        if (yNorm < barHeight && segDist < 0.8) {
            vec3 segColor = mix(vec2(0.0, 0.7), vec2(1.0, 0.2), yNorm / barHeight).xyy;
            if (yNorm > barHeight - 0.05) segColor = vec3(1.0, 1.0, 1.0);
            col += segColor * 1.5;
        }
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    col *= smoothstep(1.15, 0.75, abs(uv.x));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
