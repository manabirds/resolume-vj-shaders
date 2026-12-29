/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Kinetic 3D Miura-ori tessellated origami wall with polar log-spiral interference, analytical facet normals, and neon creases [Layer4 / Main Visual]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uCellScale", "TYPE": "float", "DEFAULT": 5.5, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uFoldDepth", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uCreaseGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uLightAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSpiralTwist", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
float shapeAudio(float v) {
    return pow(clamp(v, 0.0, 1.0), 2.5);
}

vec3 origamiPalette(float t) {
    vec3 a = vec3(0.06, 0.09, 0.16);
    vec3 b = vec3(0.14, 0.22, 0.34);
    vec3 c = vec3(0.95, 0.42, 0.18);
    return mix(mix(a, b, smoothstep(0.0, 0.65, t)), c, smoothstep(0.55, 1.0, t) * 0.45);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float cyc = (uSpeed <= 0.001) ? 0.0 : max(1.0, floor(uSpeed * 4.0 + 0.5));
    float loopPhase = fract(TIME / 8.0) * 6.28318530718 * cyc;

    float bass = shapeAudio(audioBass) * uAudioGain;
    float med  = shapeAudio(audioMed) * uAudioGain;
    float high = shapeAudio(audioHigh) * uAudioGain;

    float r = length(uv);
    float ang = atan(uv.y, uv.x + 1e-6);
    float logR = log(max(r, 0.015));

    float spiralCW = sin(logR * 6.0 - ang * 3.0 + loopPhase);
    float spiralCCW = sin(logR * 6.0 + ang * 3.0 - loopPhase);
    float radialRipple = sin(r * 10.0 - loopPhase * 2.0) * (0.45 + 0.85 * bass);

    vec2 spiralVec = vec2(cos(ang + logR * 2.2), sin(ang + logR * 2.2));
    vec2 p = uv * uCellScale + spiralVec * (0.16 * uSpiralTwist * (spiralCW + spiralCCW));

    float row = floor(p.y);
    float fy = fract(p.y);
    float zigDir = (mod(row, 2.0) < 0.5) ? 1.0 : -1.0;

    float shearedX = p.x + zigDir * 0.42 * (fy - 0.5);
    float colIdx = floor(shearedX);
    float fx = fract(shearedX);
    float panelSign = (mod(colIdx, 2.0) < 0.5) ? 1.0 : -1.0;

    float waveMod = 0.55 * spiralCW * spiralCCW + 0.45 * radialRipple;
    float foldAmp = clamp(uFoldDepth * (0.65 + 0.65 * bass) + 0.25 * uSpiralTwist * waveMod, 0.08, 1.5);

    vec3 N = normalize(vec3(panelSign * 0.85 * foldAmp, zigDir * 0.48 * foldAmp, 1.0));
    float lightTheta = loopPhase + med * 1.5 + uLightAngle * 6.28318530718;
    vec3 L = normalize(vec3(cos(lightTheta) * 0.85, sin(lightTheta) * 0.85, 0.72));
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 H = normalize(L + V);

    float diff = max(dot(N, L), 0.0);
    float spec = pow(max(dot(N, H), 0.0), 30.0);
    float rim  = pow(1.0 - max(dot(N, V), 0.0), 2.6);

    float toneIdx = 0.5 + 0.5 * sin(colIdx * 0.45 + row * 0.35 + logR * 1.8);
    vec3 facetAlbedo = origamiPalette(toneIdx);
    vec3 col = facetAlbedo * (0.25 + 1.2 * diff);
    col += vec3(0.22, 0.62, 0.92) * spec * (1.1 + 0.8 * med);
    col += vec3(0.96, 0.44, 0.22) * rim * (0.35 + 0.65 * bass);

    float dVert = min(fx, 1.0 - fx);
    float dHorz = min(fy, 1.0 - fy);
    float dCrease = min(dVert, dHorz);
    float fw = max(fwidth(dCrease), 0.0015);
    float edgeMask = 1.0 - smoothstep(0.014, 0.014 + fw * 1.8, dCrease);
    float edgeHalo = exp(-dCrease * 15.0) * 0.4;

    vec3 mtnColor = vec3(0.15, 0.92, 1.0);
    vec3 valColor = vec3(1.0, 0.32, 0.68);
    vec3 creaseCol = mix(valColor, mtnColor, step(dVert, dHorz));
    float pulse = 0.7 + 0.6 * high + 0.35 * max(radialRipple, 0.0);
    col += creaseCol * (edgeMask * 1.45 + edgeHalo) * uCreaseGlow * pulse;

    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
