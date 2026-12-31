/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "A luminous parametric Lissajous ribbon loops gracefully inside generous black negative space, trailing layered phosphor afterglow ribbons behind its bright continuously morphing comet-like phase path. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uFreqA",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 7.0
    },
    {
      "NAME": "uFreqB",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.008,
      "MIN": 0.002,
      "MAX": 0.025
    },
    {
      "NAME": "uAudioMid",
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
  ],
  "CREDIT": "Expert VJ Programmer",
  "TYPE": "FF_SOURCE"
}*/
precision mediump float;

float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioMod = 1.0 + 0.5 * shapeAudio(uAudioMid);
    
    vec3 col = vec3(0.0);
    float minDist = 10.0;
    
    vec2 prevPos = vec2(0.0);
    for (int i = 0; i < 48; i++) {
        float ft = float(i) / 47.0;
        float pt = t - ft * 0.4;
        float x = 0.45 * sin(uFreqA * pt + 0.3) * audioMod;
        float y = 0.45 * sin(uFreqB * pt) * audioMod;
        vec2 currPos = vec2(x, y);
        
        if (i > 0) {
            vec2 pa = uv - prevPos;
            vec2 ba = currPos - prevPos;
            float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
            float d = length(pa - ba * h);
            minDist = min(minDist, d);
            
            float trail = (1.0 - ft);
            vec3 segmentColor = mix(vec3(0.0, 0.9, 1.0), vec3(0.1, 1.0, 0.6), ft);
            col += segmentColor * (uGlow / (d * d + 0.0001)) * trail * 0.15;
        }
        prevPos = currPos;
    }
    
    col += vec3(1.0, 1.0, 1.0) * (uGlow / (minDist * minDist + 0.0005)) * 0.25;
    col = col / (1.0 + col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
