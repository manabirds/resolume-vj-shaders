/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Discrete vertical strips of glowing cyan pixels cascade down the screen at varying speeds, leaving fading trails against the pure black void.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uColumns", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 }, { "NAME": "uTailLength", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    float high = shapeAudio(audioHigh);
    
    float colIndex = floor((uv.x + 0.5) * uColumns);
    float speedHash = fract(sin(colIndex * 12.9898) * 43758.5453);
    float drop = fract(uv.y * 0.5 + t * (0.5 + speedHash * 1.5));
    
    float rain = step(1.0 - uDensity, fract(sin(colIndex) * 100.0)) * smoothstep(uTailLength, 0.0, drop);
    
    vec3 col = vec3(0.0, 0.9, 0.6) * rain * (1.0 + high * 1.5);
    col += vec3(1.0, 1.0, 1.0) * rain * step(0.95, drop);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
