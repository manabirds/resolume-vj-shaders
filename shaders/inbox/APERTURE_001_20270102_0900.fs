/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Fourteen razor-edged overlapping shutter blades pivot synchronously around tangent hinges over pure black, dilating smoothly to guard a crisp circular central dark eye.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 }, { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uBlades", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 24.0 }, { "NAME": "uOpenAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.35, "MAX": 1.0 }, { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 36.0, "MIN": 12.0, "MAX": 72.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= max(uScale, 0.1);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float openAmt = max(uOpenAmount + 0.2 * audioKick * sin(t), 0.35);
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    float sector = 6.2831853 / uBlades;
    float fa = mod(a + t, sector) - sector * 0.5;
    float bladeDist = abs(fa) - (openAmt * 0.4 + 0.1 * sin(r * 10.0 - t));
    float edge = smoothstep(0.02, 0.0, bladeDist) * smoothstep(openAmt * 0.3, openAmt * 0.3 + 0.05, r);
    float ticks = step(0.85, fract(a * uTickDensity * 0.15)) * step(openAmt * 0.45, r) * step(r, openAmt * 0.45 + 0.04);
    vec3 col = vec3(0.1, 0.6, 1.0) * edge * uGlow + vec3(0.8, 0.9, 1.0) * ticks * (1.0 + uAudioHigh);
    col = acesApprox(col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, lum), alpha);
}
