/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-contrast Moire interference pattern with rotating grid.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 }, { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed * 0.1, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float aFFT = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);
    float r = length(uv);
    float cWave = sin(r * uDensity - t * 2.0);
    float c = cos(t * 0.5);
    float s = sin(t * 0.5);
    mat2 rot = mat2(c, -s, s, c);
    vec2 uvRot = rot * uv;
    float gWave = sin((uvRot.x + uOffset) * uDensity);
    float interference = cWave * gWave * (1.0 + aFFT);
    float d = abs(interference) / max(fwidth(interference), 1.0e-4);
    float luma = exp(-d * 0.1) * (uSharpness * 0.1);
    vec3 col = vec3(luma * 0.1, luma * 0.8, luma * 1.0);
    col = (1.0 - exp(-col * 1.3));
    col = smoothstep(0.02, 0.08, col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
