/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Geometric optical iris shutter overlay with pure black background and safe center zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uBlades", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uOpenAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.35, "MAX": 1.0 }, { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 32.0, "MIN": 12.0, "MAX": 64.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float openAmt = max(uOpenAmount + audioKick * 0.25, 0.35);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float blades = floor(uBlades);
    float segment = 6.2831853 / blades;
    float sector = mod(a + t, segment) - segment * 0.5;
    
    float bladeDist = abs(sector) - (openAmt * 0.4 + r * 0.3);
    float edge = smoothstep(0.02, 0.0, bladeDist);
    
    float ticks = abs(sin(a * uTickDensity)) * step(0.45, r) * step(r, 0.52);
    
    vec3 col = vec3(0.0);
    vec3 iceBlue = vec3(0.2, 0.8, 1.0);
    vec3 coolWhite = vec3(0.9, 0.95, 1.0);
    vec3 sapphire = vec3(0.05, 0.2, 0.6);
    
    col += iceBlue * edge * uGlow;
    col += coolWhite * smoothstep(0.005, 0.001, abs(r - openAmt)) * 0.8;
    col += sapphire * ticks * (1.0 + uAudioMid);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
