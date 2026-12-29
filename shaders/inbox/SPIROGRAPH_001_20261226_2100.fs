/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Intricate epitrochoid and hypotrochoid curves trace iridescent geometric halos around a preserved dark center, shimmering with thin-film interference glows.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.75 }, { "NAME": "uHarmonicRatio", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 11.0 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float loopProgress = mod(TIME * uSpeed * 0.1, 1.0);
    float t = loopProgress * 6.2831853;
    float theta = atan(uv.y, uv.x);
    
    float curve = sin(theta * uHarmonicRatio + t) * 0.2 + 0.5;
    float dist = abs(r - (0.5 + curve * 0.2) * uScale);
    float intensity = 0.01 / (dist + 0.005) * uGlow;
    
    vec3 iridescence = 0.5 + 0.5 * cos(6.2831853 * (r * vec3(1.0, 1.2, 1.4) + t * 0.2));
    vec3 col = iridescence * intensity;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
