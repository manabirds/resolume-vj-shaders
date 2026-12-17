/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sweeping Laser Scan Beams Overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec3 aces(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float low = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

    vec3 accum = vec3(0.0);
    float stepCount = floor(uBeamCount);

    for (float i = 0.0; i < 16.0; i += 1.0) {
        if (i >= stepCount) break;
        float ang = t * 0.4 + (i / stepCount) * 3.14159265;
        vec2 dir = vec2(cos(ang), sin(ang));
        float offset = sin(t + i * 1.5) * uSpread;
        float dist = abs(dot(uv, vec2(-dir.y, dir.x)) - offset);
        float beam = exp(-dist * uSharpness) * (1.0 + low * 1.5);

        vec3 bCol = 0.5 + 0.5 * cos(vec3(0.0, 0.33, 0.67) * 6.283 + i * 0.6 + t);
        accum += bCol * beam;
    }

    accum *= smoothstep(1.3, 0.6, length(uv));
    vec3 col = aces(accum);

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
