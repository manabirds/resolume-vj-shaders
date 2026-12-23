/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Moire Laser Grid Interference", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 }, { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopP = mod(TIME * uSpeed * 0.2, 8.0) / 8.0;
    float t = loopP * 6.2831853;
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    float audioVal = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);
    float wave1 = sin(r * uDensity - t * 2.0 + audioVal * 3.0);
    float c = cos(t * 0.5);
    float s = sin(t * 0.5);
    mat2 rot = mat2(c, -s, s, c);
    vec2 uvRot = rot * uv;
    float wave2 = sin((uvRot.x + uOffset) * uDensity) * cos((uvRot.y - uOffset) * uDensity);
    float pattern = abs(wave1 * wave2);
    float laser = exp(-pattern * uSharpness);
    vec3 col = vec3(0.0, 1.0, 0.8) * laser * (1.0 + audioVal * 2.0);
    float luma = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
