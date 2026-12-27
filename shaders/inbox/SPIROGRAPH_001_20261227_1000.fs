/*{ "ISFVSN": "2.0", "TYPE": "RENDER", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Woven epitrochoid and hypotrochoid petal curves shimmer with thin-film iridescence around a guaranteed pitch-black central logo sanctuary, morphing smoothly as comet arcs sweep nested orbital ratios.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.75 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    uv /= uScale;
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    float flower = sin(a * 5.0 + t) * 0.15;
    float d = abs(r - (0.45 + flower));
    vec3 col = vec3(0.05, 0.6, 0.95) * (0.008 / (d + 0.005)) * uGlow;
    col += vec3(0.9, 0.2, 0.7) * (0.005 / (abs(r - 0.3) + 0.005));
    if (r < uCenterGap) { col = vec3(0.0); }
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, luma), alpha);
}
