/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Glowing dual quarter-circle Truchet tile arcs weave endless looping pathways over pitch black, rerouting bright traveling pulses whenever discrete tiles snap into new orientations.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 }, { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash21(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    vec2 gv = fract(uv) - 0.5;
    vec2 id = floor(uv);
    
    float h = hash21(id);
    float flip = step(0.5, h);
    if (flip > 0.5) gv.x *= -1.0;
    
    float d1 = abs(length(gv - 0.5) - 0.5);
    float d2 = abs(length(gv + 0.5) - 0.5);
    float arcDist = min(d1, d2);
    
    float line = smoothstep(uLineWidth + 0.01, uLineWidth - 0.01, arcDist);
    
    float bassBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float pulse = sin((id.x + id.y) * 0.5 - TIME * uSpeed * 3.0 + phase * 6.2831853) * 0.5 + 0.5;
    pulse = pow(pulse, 3.0) * (1.0 + 2.0 * bassBoost);
    
    vec3 col = vec3(0.1, 0.75, 0.95) * line * (0.4 + 0.6 * pulse);
    col += vec3(0.9, 0.95, 1.0) * line * pulse * 0.8;
    
    float l = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, l);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
