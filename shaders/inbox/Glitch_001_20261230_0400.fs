/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Vibrant chromatic aberration tears horizontal scanlines across the frame while neon green data streams cascade down in fractured blocks.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uGlitchIntensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0);
    float high = shapeAudio(audioHigh);
    
    float slice = floor(uv.y * 20.0 + t * 5.0);
    float noise = fract(sin(slice * 43.12) * 43758.5453);
    
    vec2 shiftUv = uv;
    if (noise > 0.7) {
        shiftUv.x += (noise - 0.85) * uGlitchIntensity * (1.0 + high);
    }
    
    float stream = step(0.8, fract(shiftUv.x * 10.0 + shiftUv.y * 5.0 + t * 3.0));
    float scan = abs(sin(shiftUv.y * 100.0));
    
    vec3 col = vec3(0.0);
    col.r += stream * scan * 1.0;
    col.g += stream * scan * 1.5;
    col.b += stream * scan * 0.8;
    col *= uGlow;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
