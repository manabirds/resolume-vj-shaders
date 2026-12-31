/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stacked layers of razor-sharp glowing V-shaped chevron laser frames race upward along the outer edges while protecting a pitch-black center.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uSlope", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uSpacing", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.2, "MAX": 0.6 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float layer3Alpha(vec3 col, float floorLow, float floorHigh) { float lum = dot(col, vec3(0.2126, 0.7152, 0.0722)); return smoothstep(floorLow, floorHigh, lum);
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    if (abs(uv.x) < uCenterGap && uv.y > -0.3 && uv.y < 0.3) { gl_FragColor = vec4(0.0); return; }
    vec2 p = vec2(abs(uv.x), uv.y) * uScale;
    float t = mod(TIME * uSpeed * uDirection, 8.0) / 8.0 * 6.2831853;
    float chevron = abs(p.y - p.x * uSlope);
    float f = fract(chevron - t);
    float line = smoothstep(0.05, 0.0, abs(f - 0.5));
    vec3 col = vec3(0.1, 0.85, 1.0) * line * uGlow + vec3(0.6, 0.2, 0.9) * (0.05 / (chevron + 0.05));
    col = acesApprox(col);
    float alpha = layer3Alpha(col, 0.02, 0.08) * uAlphaMode;
    gl_FragColor = vec4(col, alpha);
}
