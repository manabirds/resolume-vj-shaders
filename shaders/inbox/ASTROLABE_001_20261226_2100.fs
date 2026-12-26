/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Interlocking brass-toned gimbal rings etched with fine degree graduations rotate on conflicting tilted axes around a pristine central void.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uAudioReact", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uExposure", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.4 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.4, 8.0);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float ring1 = abs(r - 0.48);
    float ring2 = abs(r - 0.62);
    float ticks1 = abs(sin(theta * 36.0 + t * 2.0)) * step(ring1, 0.02);
    float ticks2 = abs(sin(theta * 48.0 - t * 1.5)) * step(ring2, 0.02);
    float line1 = smoothstep(0.015, 0.0, ring1) + ticks1;
    float line2 = smoothstep(0.015, 0.0, ring2) + ticks2;
    vec3 col = vec3(1.0, 0.8, 0.3) * line1 * uGlow + vec3(0.3, 0.8, 1.0) * line2 * uGlow;
    col *= step(uCenterGap, r);
    col = acesApprox(col * uExposure);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(luma * 1.5, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
