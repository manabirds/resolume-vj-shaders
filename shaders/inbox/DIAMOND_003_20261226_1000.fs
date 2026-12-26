/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Mirrored horizontal kite-diamond facets fan outward in alternating rotational shells, flanking a clean pitch-black center logo safe zone with sharp grazing edge flares.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uAspectSkew", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uFlareGain", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * uDirection, 8.0) / 8.0 * 6.2831853;
    float audioP = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float dist = abs(uv.x) + abs(uv.y) * uAspectSkew;
    if (dist < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    float pattern = sin(dist * uScale - t) * 0.5 + 0.5;
    float edge = abs(fract(dist * uScale * 0.5 - t) - 0.5) / fwidth(dist * uScale * 0.5);
    float wire = 1.0 - min(edge, 1.0);
    vec3 col = vec3(0.1, 0.8, 1.0) * wire * uGlow;
    col += vec3(0.9, 0.2, 0.7) * (1.0 - pattern) * audioP;
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(smoothstep(0.02, 0.08, luma), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
