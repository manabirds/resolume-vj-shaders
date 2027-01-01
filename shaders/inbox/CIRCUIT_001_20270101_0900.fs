/*{
"ISFVSN": "2.0",
"CATEGORIES": ["CIRCUIT"],
"DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical 45-degree etched PCB bus lanes radiate toward glowing annular via pads from a clean central cutout, carrying clock-synced data bursts across pure blackness.",
"INPUTS": [
{"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0},
{"NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 20.0},
{"NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.0},
{"NAME": "uTraceDensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0},
{"NAME": "uPacketRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0},
{"NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 0.8},
{"NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
{"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
]
}*/
#ifdef GL_ES
precision mediump float;
#endif

float hash(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv = abs(uv);
    vec2 gridUV = uv * uScale;
    vec2 id = floor(gridUV);
    vec2 f = fract(gridUV);
    
    float d = min(abs(f.x - 0.5), abs(f.y - 0.5));
    float trace = smoothstep(0.08, 0.02, d);
    
    float h = hash(id);
    float packet = step(0.8, h) * smoothstep(0.2, 0.0, abs(fract(f.x + TIME * uSpeed * uPacketRate + h) - 0.5));
    packet *= (1.0 + 2.0 * pow(clamp(uAudioLow, 0.0, 1.0), 2.5));
    
    float centerMask = smoothstep(uCenterDim, uCenterDim + 0.2, length(uv));
    
    vec3 col = vec3(0.0, 0.8, 1.0) * trace * uGlow * centerMask;
    col += vec3(1.0, 0.1, 0.8) * packet * centerMask;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
