/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Neon data streams and dynamic RGB glitch waves on pure black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 15.0, "MIN": 5.0, "MAX": 40.0 }, { "NAME": "uGlitchIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioMed", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0;

    float slice = floor(uv.y * uDensity + loopT * 20.0);
    float glitchOffset = step(0.85, fract(sin(slice + loopT * 10.0) * 43758.5453)) * (uGlitchIntensity * 0.2);
    
    vec2 glUv = uv + vec2(glitchOffset, 0.0);

    float stream = fract(glUv.y * 5.0 - loopT * 10.0 + sin(glUv.x * 10.0));
    float lineMask = smoothstep(0.0, 0.1, abs(fract(glUv.x * uDensity) - 0.5));
    
    vec3 col = vec3(0.0);
    float rChannel = smoothstep(0.7, 0.9, sin(glUv.y * 20.0 + loopT * 6.28 + glitchOffset));
    float gChannel = smoothstep(0.7, 0.9, cos(glUv.x * 20.0 - loopT * 6.28));
    float bChannel = smoothstep(0.6, 0.9, sin((glUv.x - glUv.y) * 15.0 + loopT * 12.0));

    col.r += rChannel * (1.0 - lineMask);
    col.g += gChannel * lineMask;
    col.b += bChannel * (0.5 + 0.5 * sin(loopT * 6.28));

    col *= (1.0 + uAudioMed * 1.5);

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }

    gl_FragColor = vec4(col, alpha);
}
