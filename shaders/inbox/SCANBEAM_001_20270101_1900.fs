/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Blinding razor-sharp laser scan beams sweep back and forth across the dark field, cutting through volumetric dust haze with intense linear illumination. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
precision mediump float;
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec3 col = vec3(0.0);
    for(int i = 0; i < 8; i++) {
        float fi = float(i);
        if(fi >= uBeamCount) break;
        float ang = t + fi * uSpread;
        vec2 dir = vec2(cos(ang), sin(ang));
        float d = abs(dot(uv, dir));
        float beam = pow(clamp(1.0 - d * uSharpness, 0.0, 1.0), 2.0);
        beam *= (1.0 + 2.5 * pow(clamp(uAudioLow, 0.0, 1.0), 2.5));
        col += mix(vec3(0.1, 0.9, 0.5), vec3(0.9, 0.2, 1.0), fi / uBeamCount) * beam;
    }
    col = col / (1.0 + col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * alpha, alpha);
}
