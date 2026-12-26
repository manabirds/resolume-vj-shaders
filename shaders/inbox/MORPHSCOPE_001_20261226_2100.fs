/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A glowing green CRT vector beam smoothly transitions between a smooth circular loop and a razor-sharp pointed star shape within a protected dark center.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uPoints", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 9.0 }, { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.5, 8.0);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float morphVal = uMorph + 0.2 * sin(t * 6.2831853);
    float starRadius = 0.4 + 0.1 * morphVal * cos(uPoints * theta);
    float dist = abs(r - starRadius);
    float line = 0.01 / (dist + 0.005) * uGlow;
    vec3 col = vec3(0.2, 1.0, 0.6) * line;
    col *= step(uCenterGap, r);
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(luma * 1.5, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
