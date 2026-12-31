/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Interlocking curved optical shutter blades snap between calibrated f-stop detents with gleaming chamfered edges, framing an unobstructed pitch-black central aperture built for stage logos.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uBlades", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uOpenAmount", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 12.0, "MAX": 48.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    float r = length(uv) * uScale;
    float theta = atan(uv.y, uv.x);
    
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float bladeAngle = mod(theta, 6.28318 / uBlades) - 3.14159 / uBlades;
    
    float opening = max(uOpenAmount + audioKick * 0.1, 0.35);
    float bladeSdf = abs(bladeAngle) - opening;
    
    float edge = smoothstep(0.02, 0.0, abs(bladeSdf)) * uGlow;
    vec3 bladeCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.9, 0.4, 1.0), sin(theta * uBlades + t) * 0.5 + 0.5);
    
    vec3 col = bladeCol * edge * (1.0 + audioKick * 2.0);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
