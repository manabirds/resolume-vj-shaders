/*{
"ISFVSN": "2.0",
"CATEGORIES": ["GLITCH"],
"DESCRIPTION": "[Layer3 / Blend: Add or Screen] Burst-gated horizontal scanline slices tear scrolling telemetry bars into mismatched spectral lag silhouettes separated by razor-sharp pitch-black dropout gutters.",
"INPUTS": [
{"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0},
{"NAME": "uIntensity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 2.0},
{"NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
{"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
]
}*/
#ifdef GL_ES
precision mediump float;
#endif

float rand(vec2 co){
    return fract(sin(dot(co.xy ,vec2(12.9898,78.233))) * 43758.5453);
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float t = TIME * uSpeed;
    
    float slice = floor(uv.y * 30.0 + t * 5.0);
    float jitter = (rand(vec2(slice, floor(t))) - 0.5) * uIntensity * 0.2;
    if (rand(vec2(slice, t)) > 0.7) uv.x += jitter;
    
    float grid = abs(sin(uv.y * 200.0));
    float bars = step(0.5, sin(uv.x * 10.0 + t * 3.0));
    
    vec3 col = vec3(0.0);
    col.r += bars * step(0.4, sin(uv.y * 50.0 - t * 4.0));
    col.g += bars * step(0.4, sin(uv.y * 50.0 - t * 4.0 + 0.1));
    col.b += bars * step(0.4, sin(uv.y * 50.0 - t * 4.0 + 0.2));
    
    col *= (1.0 - grid * 0.5);
    col += vec3(0.1, 0.8, 1.0) * pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * step(0.8, rand(vec2(t, uv.y)));
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
