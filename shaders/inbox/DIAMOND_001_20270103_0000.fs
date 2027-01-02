/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested razor-sharp geometric diamond wireframes frame a clean pitch-black center logo zone while firing flares at their corners.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uAspectSkew", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uFlareGain", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.5, 8.0) * 0.78539816;
    float l1 = abs(uv.x) + abs(uv.y) * uAspectSkew;
    float dist = l1;
    float audioKick = shapeAudio(audioBass);
    float phase = fract(dist * uScale * 2.0 - t * uDirection + 0.1 * audioKick);
    float line = smoothstep(0.03, 0.0, abs(phase - 0.5) - 0.03);
    float centerMask = smoothstep(uCenterGap - 0.1, uCenterGap + 0.1, l1);
    float flare = uFlareGain * pow(max(0.0, 1.0 - length(uv) * 2.5), 3.0) * (0.5 + 0.5 * sin(t * 4.0));
    vec3 col = vec3(0.1, 0.7, 1.0) * line * centerMask * uGlow;
    col += vec3(0.9, 0.95, 1.0) * flare * centerMask;
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
