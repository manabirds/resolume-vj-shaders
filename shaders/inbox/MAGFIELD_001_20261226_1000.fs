/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uPoleDist", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uFieldDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 }, { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ], "DESCRIPTION": "Symmetrical analytical magnetic dipole field loops arch between twin separated poles as compressed luminous flux packets glide rhythmically along each closed streamline against pitch black. [Layer3 / Blend: Add or Screen]" }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p1 = uv - vec2(uPoleDist, 0.0);
    vec2 p2 = uv + vec2(uPoleDist, 0.0);
    
    float r1 = length(p1);
    float r2 = length(p2);
    
    float dip = (uv.x / max(r1*r1, 0.01)) - (uv.x / max(r2*r2, 0.01));
    float fieldVal = abs(sin(dip * uFieldDensity + t * uPulseRate));
    
    float audioVal = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float lineGlow = 0.01 / (abs(sin(dip * uFieldDensity)) + 0.01);
    lineGlow *= fieldVal * (1.0 + audioVal * 2.0);
    
    vec3 col = vec3(0.0);
    col += vec3(0.1, 0.6, 1.0) * lineGlow * uGlow;
    col += vec3(0.8, 0.2, 1.0) * pow(lineGlow, 2.0);
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
