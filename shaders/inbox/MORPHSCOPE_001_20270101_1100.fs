/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An envelope-triggered CRT vector oscilloscope ring sweeps glowing phosphor persistence trails while morphing fluidly between a razor circle and a curved star around a pitch-black logo bore.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uPoints", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 9.0 }, { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float safeMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.05, r);
    
    float starMod = cos(theta * uPoints + t) * 0.15 * uMorph;
    float targetRadius = 0.35 + starMod;
    float d = abs(r - targetRadius);
    
    float phosphor = smoothstep(0.015, 0.001, d) * uGlow;
    vec3 col = mix(vec3(1.0, 0.7, 0.3), vec3(0.1, 0.8, 1.0), sin(t) * 0.5 + 0.5) * phosphor;
    
    col *= safeMask;
    col = acesApprox(col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
